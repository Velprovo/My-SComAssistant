using System;
using System.Collections.Generic;
using System.Text;

namespace SComAssistant.Utils
{
    public static class HexCodec
    {
        private static readonly char[] Separators = { ' ', '\t', '\r', '\n', ',', '-', ';' };

        public static byte[] Parse(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return new byte[0];

            var parts = text.Split(Separators, StringSplitOptions.RemoveEmptyEntries);
            var bytes = new List<byte>(parts.Length);

            for (var i = 0; i < parts.Length; i++)
            {
                var token = parts[i].Trim();
                if (token.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
                    token = token.Substring(2);

                if (token.Length == 0)
                    continue;

                if (token.Length <= 2)
                {
                    bytes.Add(ParseSingleByte(token, parts[i]));
                }
                else if (token.Length % 2 == 0)
                {
                    for (var j = 0; j < token.Length; j += 2)
                    {
                        var pair = token.Substring(j, 2);
                        bytes.Add(ParseSingleByte(pair, parts[i]));
                    }
                }
                else
                {
                    throw new FormatException("HEX 数据“" + parts[i] + "”长度无效，请输入 2 位一组的十六进制字节（例如 11 22 或 1122）。");
                }
            }

            return bytes.ToArray();
        }

        private static byte ParseSingleByte(string hex, string rawToken)
        {
            for (var i = 0; i < hex.Length; i++)
            {
                var c = hex[i];
                var valid = (c >= '0' && c <= '9')
                            || (c >= 'a' && c <= 'f')
                            || (c >= 'A' && c <= 'F');
                if (!valid)
                    throw new FormatException("HEX 数据“" + rawToken + "”包含非法字符“" + c + "”。");
            }

            try
            {
                return Convert.ToByte(hex, 16);
            }
            catch (Exception ex) when (ex is FormatException || ex is OverflowException)
            {
                throw new FormatException("HEX 数据“" + rawToken + "”无法解析为有效字节。", ex);
            }
        }

        public static string Format(byte[] data, int offset = 0, int count = -1, bool trailingSpace = false)
        {
            if (data == null || data.Length == 0)
                return string.Empty;

            if (offset < 0 || offset > data.Length)
                throw new ArgumentOutOfRangeException("offset");

            var length = count < 0 ? data.Length - offset : count;
            if (length <= 0)
                return string.Empty;
            if (offset + length > data.Length)
                throw new ArgumentOutOfRangeException("count");

            var sb = new StringBuilder(length * 3);
            for (var i = 0; i < length; i++)
            {
                if (i > 0)
                    sb.Append(' ');
                sb.Append(data[offset + i].ToString("X2"));
            }

            if (trailingSpace)
                sb.Append(' ');

            return sb.ToString();
        }

        public static byte?[] ParseMask(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return new byte?[0];

            var parts = text.Split(Separators, StringSplitOptions.RemoveEmptyEntries);
            var mask = new List<byte?>(parts.Length);

            for (var i = 0; i < parts.Length; i++)
            {
                var token = parts[i].Trim();
                if (token.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
                    token = token.Substring(2);

                if (token.Length == 0)
                    continue;

                if (token == "?" || token == "*" || token == "??" || token == "**")
                {
                    mask.Add(null);
                }
                else if (token.Length <= 2)
                {
                    mask.Add(ParseSingleByte(token, parts[i]));
                }
                else if (token.Length % 2 == 0)
                {
                    for (var j = 0; j < token.Length; j += 2)
                    {
                        var pair = token.Substring(j, 2);
                        if (pair == "??" || pair == "**")
                            mask.Add(null);
                        else
                            mask.Add(ParseSingleByte(pair, parts[i]));
                    }
                }
                else
                {
                    throw new FormatException("触发 HEX 掩码“" + parts[i] + "”长度无效，可使用 11 ?? 33 或 AA??55。");
                }
            }

            return mask.ToArray();
        }

        public static string Normalize(string text)
        {
            var bytes = Parse(text);
            return Format(bytes, 0, bytes.Length, false);
        }
    }
}
