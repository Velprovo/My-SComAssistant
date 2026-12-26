using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Management;
using System.Text.RegularExpressions;

namespace SComAssistant.Services
{
    public sealed class SerialPortItem
    {
        public string PortName { get; set; }
        public string FriendlyName { get; set; }

        public string DisplayName
        {
            get
            {
                if (string.IsNullOrWhiteSpace(FriendlyName))
                    return PortName;
                return PortName + " - " + FriendlyName;
            }
        }

        public override string ToString()
        {
            return DisplayName;
        }
    }

    public static class SerialPortCatalog
    {
        private static readonly Regex ComPortRegex = new Regex(@"\((COM\d+)\)", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex PortNumberRegex = new Regex(@"(\d+)$", RegexOptions.Compiled);

        public static List<SerialPortItem> GetAvailablePorts()
        {
            var rawNames = SerialPort.GetPortNames()
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Select(name => name.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var descriptions = QueryFriendlyDescriptions();
            var items = new List<SerialPortItem>(rawNames.Count);

            foreach (var name in rawNames)
            {
                string friendly;
                descriptions.TryGetValue(name, out friendly);
                items.Add(new SerialPortItem
                {
                    PortName = name,
                    FriendlyName = friendly ?? string.Empty
                });
            }

            return items
                .OrderBy(item => ParsePortNumber(item.PortName))
                .ThenBy(item => item.PortName, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        private static Dictionary<string, string> QueryFriendlyDescriptions()
        {
            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT Caption, Name FROM Win32_PnPEntity WHERE Name LIKE '%(COM%)'"))
                using (var results = searcher.Get())
                {
                    foreach (var obj in results)
                    {
                        var raw = Convert.ToString(obj["Name"]) ?? Convert.ToString(obj["Caption"]);
                        if (string.IsNullOrWhiteSpace(raw))
                            continue;

                        var match = ComPortRegex.Match(raw);
                        if (!match.Success)
                            continue;

                        var portName = match.Groups[1].Value.ToUpperInvariant();
                        var description = ComPortRegex.Replace(raw, string.Empty).Trim();
                        description = description.Trim('-', ' ');
                        if (!map.ContainsKey(portName) && description.Length > 0)
                            map[portName] = description;
                    }
                }
            }
            catch
            {
                // Graceful fallback to raw COM port names when WMI is unavailable
            }

            return map;
        }

        private static int ParsePortNumber(string portName)
        {
            if (string.IsNullOrEmpty(portName))
                return int.MaxValue;

            var match = PortNumberRegex.Match(portName);
            int number;
            if (match.Success && int.TryParse(match.Groups[1].Value, out number))
                return number;

            return int.MaxValue;
        }
    }
}
