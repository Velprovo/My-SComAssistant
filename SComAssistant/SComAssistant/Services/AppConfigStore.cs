using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Text;
using SComAssistant.Models;

namespace SComAssistant.Services
{
    public sealed class AppConfigStore
    {
        private readonly string configFilePath;

        public static string DefaultConfigPath
        {
            get
            {
                var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                return Path.Combine(appData, "SComAssistant", "config.json");
            }
        }

        public string ConfigFilePath
        {
            get { return configFilePath; }
        }

        public AppConfigStore()
            : this(DefaultConfigPath)
        {
        }

        public AppConfigStore(string filePath)
        {
            configFilePath = string.IsNullOrWhiteSpace(filePath) ? DefaultConfigPath : filePath;
        }

        public AppConfig Load()
        {
            try
            {
                if (!File.Exists(configFilePath))
                    return AppConfig.CreateDefault();

                using (var stream = new FileStream(configFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    var serializer = new DataContractJsonSerializer(typeof(AppConfig));
                    var config = serializer.ReadObject(stream) as AppConfig;
                    if (config == null)
                        return AppConfig.CreateDefault();

                    config.EnsureDefaults();
                    return config;
                }
            }
            catch
            {
                return AppConfig.CreateDefault();
            }
        }

        public void Save(AppConfig config)
        {
            if (config == null)
                throw new ArgumentNullException("config");

            WriteJsonAtomic(configFilePath, config);
        }

        public static void ExportReplyTemplates(string filePath, List<AutoReplyTemplateConfig> templates)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("文件路径不能为空。", "filePath");

            var list = templates ?? new List<AutoReplyTemplateConfig>();
            WriteJsonAtomic(filePath, list);
        }

        public static List<AutoReplyTemplateConfig> ImportReplyTemplates(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("文件路径不能为空。", "filePath");

            using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                var serializer = new DataContractJsonSerializer(typeof(List<AutoReplyTemplateConfig>));
                var result = serializer.ReadObject(stream) as List<AutoReplyTemplateConfig>;
                if (result == null)
                    throw new InvalidDataException("模板文件格式无效。");

                foreach (var tpl in result)
                {
                    if (tpl.Frames == null)
                        tpl.Frames = new List<AutoReplyFrameConfig>();
                    if (tpl.Name == null)
                        tpl.Name = string.Empty;
                    if (tpl.TriggerText == null)
                        tpl.TriggerText = string.Empty;
                }

                return result;
            }
        }

        private static void WriteJsonAtomic<T>(string filePath, T value)
        {
            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            var tempPath = filePath + ".tmp";
            var serializer = new DataContractJsonSerializer(typeof(T));

            using (var stream = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None))
            using (var writer = JsonReaderWriterFactory.CreateJsonWriter(stream, Encoding.UTF8, true, true, "  "))
            {
                serializer.WriteObject(writer, value);
                writer.Flush();
            }

            File.Copy(tempPath, filePath, true);
            try
            {
                File.Delete(tempPath);
            }
            catch
            {
                // Best-effort cleanup of temp file
            }
        }
    }
}
