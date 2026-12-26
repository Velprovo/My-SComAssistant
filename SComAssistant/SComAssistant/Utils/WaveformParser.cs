using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SComAssistant.Utils
{
    public sealed class WaveformSample
    {
        public string[] Labels { get; set; }
        public double[] Values { get; set; }
    }

    public sealed class WaveformParser
    {
        private const int MaxLineLength = 2048;
        private const int MaxChannels = 8;
        private static readonly char[] TokenSeparators = { ',', ';', '\t', ' ' };

        private readonly StringBuilder lineBuffer = new StringBuilder();

        public void Reset()
        {
            lineBuffer.Clear();
        }

        public List<WaveformSample> FeedText(string chunk)
        {
            var samples = new List<WaveformSample>();
            if (string.IsNullOrEmpty(chunk))
                return samples;

            for (var i = 0; i < chunk.Length; i++)
            {
                var c = chunk[i];
                if (c == '\r' || c == '\n')
                {
                    if (lineBuffer.Length > 0)
                    {
                        var sample = ParseLine(lineBuffer.ToString());
                        lineBuffer.Clear();
                        if (sample != null)
                            samples.Add(sample);
                    }
                    continue;
                }

                if (lineBuffer.Length < MaxLineLength)
                    lineBuffer.Append(c);
                else
                    lineBuffer.Clear();
            }

            return samples;
        }

        private static WaveformSample ParseLine(string line)
        {
            if (string.IsNullOrWhiteSpace(line))
                return null;

            var tokens = line.Split(TokenSeparators, StringSplitOptions.RemoveEmptyEntries);
            if (tokens.Length == 0)
                return null;

            var values = new List<double>(Math.Min(tokens.Length, MaxChannels));
            var labels = new List<string>(Math.Min(tokens.Length, MaxChannels));
            var hasAnyLabel = false;

            for (var i = 0; i < tokens.Length; i++)
            {
                var token = tokens[i].Trim();
                if (token.Length == 0)
                    continue;

                var sepIdx = token.IndexOfAny(new char[] { ':', '=' });
                string label = null;
                string numText = token;

                if (sepIdx > 0 && sepIdx < token.Length - 1)
                {
                    label = token.Substring(0, sepIdx).Trim();
                    numText = token.Substring(sepIdx + 1).Trim();
                    if (label.Length > 0)
                        hasAnyLabel = true;
                }

                double parsed;
                if (!double.TryParse(numText, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out parsed))
                    return null;

                if (double.IsNaN(parsed) || double.IsInfinity(parsed))
                    return null;

                if (values.Count < MaxChannels)
                {
                    values.Add(parsed);
                    labels.Add(string.IsNullOrEmpty(label) ? ("CH" + values.Count) : label);
                }
            }

            if (values.Count == 0)
                return null;

            return new WaveformSample
            {
                Labels = hasAnyLabel ? labels.ToArray() : null,
                Values = values.ToArray()
            };
        }
    }
}
