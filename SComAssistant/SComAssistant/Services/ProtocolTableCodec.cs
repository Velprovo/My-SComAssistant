using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Xml.Linq;
using SComAssistant.Models;

namespace SComAssistant.Services
{
    public static class ProtocolTableCodec
    {
        public static readonly string[] CsvHeaders =
        {
            "协议名", "启用", "方向", "帧特征HEX", "固定帧长", "长度字节偏移", "长度附加字节", "帧尾HEX",
            "校验算法", "校验起始偏移", "字段名", "字节偏移", "字节长度", "数据类型", "字节序",
            "位范围", "系数", "偏移", "单位", "枚举映射"
        };

        private static readonly string[] ChecksumDisplayNames =
        {
            "无",
            "CRC16-Modbus(低前)",
            "CRC16-Modbus(高前)",
            "CRC16-CCITT",
            "XOR8",
            "SUM8",
            "LRC",
            "CRC32"
        };

        public static string GetChecksumDisplayName(int index)
        {
            if (index >= 0 && index < ChecksumDisplayNames.Length)
                return ChecksumDisplayNames[index];
            return "无";
        }

        public static List<ProtocolRuleConfig> ImportFile(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("文件路径不能为空。", "filePath");

            var ext = (Path.GetExtension(filePath) ?? string.Empty).ToLowerInvariant();
            if (ext == ".json")
                return ImportJson(filePath);
            if (ext == ".xlsx")
                return ImportXlsx(filePath);
            if (ext == ".csv")
                return ImportCsv(filePath);

            throw new NotSupportedException("不支持的协议表格式：" + ext + "（支持 .xlsx / .csv / .json）");
        }

        public static List<ProtocolRuleConfig> ImportJson(string filePath)
        {
            using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                var serializer = new DataContractJsonSerializer(typeof(List<ProtocolRuleConfig>));
                var result = serializer.ReadObject(stream) as List<ProtocolRuleConfig>;
                if (result == null)
                    throw new InvalidDataException("协议 JSON 文件格式无效。");

                var normalized = new List<ProtocolRuleConfig>(result.Count);
                for (var i = 0; i < result.Count; i++)
                {
                    if (result[i] != null)
                        normalized.Add(result[i].Clone());
                }
                return normalized;
            }
        }

        public static void ExportJson(string filePath, List<ProtocolRuleConfig> rules)
        {
            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            var tempPath = filePath + ".tmp";
            var serializer = new DataContractJsonSerializer(typeof(List<ProtocolRuleConfig>));
            var list = rules ?? new List<ProtocolRuleConfig>();

            using (var stream = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None))
            using (var writer = JsonReaderWriterFactory.CreateJsonWriter(stream, Encoding.UTF8, true, true, "  "))
            {
                serializer.WriteObject(writer, list);
                writer.Flush();
            }

            File.Copy(tempPath, filePath, true);
            try { File.Delete(tempPath); } catch { }
        }

        public static void ExportCsv(string filePath, List<ProtocolRuleConfig> rules)
        {
            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            var sb = new StringBuilder();
            AppendCsvRow(sb, CsvHeaders);

            if (rules != null)
            {
                for (var r = 0; r < rules.Count; r++)
                {
                    var rule = rules[r];
                    if (rule == null)
                        continue;

                    var fields = rule.Fields;
                    if (fields == null || fields.Count == 0)
                    {
                        AppendCsvRow(sb, BuildRuleRow(rule, null));
                    }
                    else
                    {
                        for (var f = 0; f < fields.Count; f++)
                            AppendCsvRow(sb, BuildRuleRow(rule, fields[f]));
                    }
                }
            }

            File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(true));
        }

        public static void ExportSampleTemplateCsv(string filePath)
        {
            var samples = new List<ProtocolRuleConfig>
            {
                ProtocolRuleConfig.CreateSampleRule(),
                ProtocolRuleConfig.CreateSampleDynamicRule()
            };
            ExportCsv(filePath, samples);
        }

        public static List<ProtocolRuleConfig> ImportCsv(string filePath)
        {
            var rawBytes = File.ReadAllBytes(filePath);
            var text = DecodeCsvBytes(rawBytes);
            var rows = ParseCsvText(text);
            return ParseRowsToRules(rows);
        }

        public static List<ProtocolRuleConfig> ImportXlsx(string filePath)
        {
            var rows = new List<List<string>>();
            using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (var archive = new ZipArchive(stream, ZipArchiveMode.Read))
            {
                var sharedStrings = ReadXlsxSharedStrings(archive);
                var sheetPath = ResolveFirstWorksheetPath(archive);
                var sheetEntry = archive.GetEntry(sheetPath);
                if (sheetEntry == null)
                    throw new InvalidDataException("Excel 文件中未找到工作表（" + sheetPath + "）。");

                using (var sheetStream = sheetEntry.Open())
                {
                    var doc = XDocument.Load(sheetStream);
                    XNamespace ns = doc.Root != null ? doc.Root.Name.Namespace : XNamespace.None;
                    var rowElements = doc.Descendants(ns + "row");
                    foreach (var rowEl in rowElements)
                    {
                        var cells = new List<string>();
                        var nextCol = 0;
                        foreach (var cellEl in rowEl.Elements(ns + "c"))
                        {
                            var refAttr = cellEl.Attribute("r");
                            var colIndex = refAttr != null ? ParseColumnIndex(refAttr.Value) : nextCol;
                            if (colIndex < 0)
                                colIndex = nextCol;

                            while (cells.Count <= colIndex)
                                cells.Add(string.Empty);

                            cells[colIndex] = ReadXlsxCellValue(cellEl, ns, sharedStrings);
                            nextCol = colIndex + 1;
                        }

                        if (!IsRowEmpty(cells))
                            rows.Add(cells);
                    }
                }
            }

            return ParseRowsToRules(rows);
        }

        private static string[] BuildRuleRow(ProtocolRuleConfig rule, ProtocolFieldConfig field)
        {
            return new string[]
            {
                rule.Name ?? string.Empty,
                rule.Enabled ? "1" : "0",
                ProtocolRuleConfig.NormalizeDirection(rule.Direction),
                rule.MatchPattern ?? string.Empty,
                rule.FixedLength.ToString(CultureInfo.InvariantCulture),
                rule.LengthByteOffset.ToString(CultureInfo.InvariantCulture),
                rule.LengthExtraBytes.ToString(CultureInfo.InvariantCulture),
                rule.TailHex ?? string.Empty,
                GetChecksumDisplayName(rule.ChecksumModeIndex),
                rule.ChecksumStartOffset.ToString(CultureInfo.InvariantCulture),
                field != null ? (field.Name ?? string.Empty) : string.Empty,
                field != null ? field.ByteOffset.ToString(CultureInfo.InvariantCulture) : string.Empty,
                field != null ? field.ByteLength.ToString(CultureInfo.InvariantCulture) : string.Empty,
                field != null ? (field.DataType ?? "uint8") : string.Empty,
                field != null ? (field.Endian ?? "BE") : string.Empty,
                field != null ? (field.BitRange ?? string.Empty) : string.Empty,
                field != null ? field.Scale.ToString(CultureInfo.InvariantCulture) : string.Empty,
                field != null ? field.Offset.ToString(CultureInfo.InvariantCulture) : string.Empty,
                field != null ? (field.Unit ?? string.Empty) : string.Empty,
                field != null ? (field.EnumMap ?? string.Empty) : string.Empty
            };
        }

        private static void AppendCsvRow(StringBuilder sb, string[] fields)
        {
            for (var i = 0; i < fields.Length; i++)
            {
                if (i > 0)
                    sb.Append(',');
                sb.Append(EscapeCsvField(fields[i]));
            }
            sb.Append("\r\n");
        }

        private static string EscapeCsvField(string value)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            if (value.IndexOfAny(new char[] { ',', '"', '\r', '\n' }) >= 0)
                return "\"" + value.Replace("\"", "\"\"") + "\"";

            return value;
        }

        private static string DecodeCsvBytes(byte[] rawBytes)
        {
            if (rawBytes == null || rawBytes.Length == 0)
                return string.Empty;

            if (rawBytes.Length >= 3 && rawBytes[0] == 0xEF && rawBytes[1] == 0xBB && rawBytes[2] == 0xBF)
                return Encoding.UTF8.GetString(rawBytes, 3, rawBytes.Length - 3);

            try
            {
                var strictUtf8 = new UTF8Encoding(false, true);
                return strictUtf8.GetString(rawBytes);
            }
            catch (DecoderFallbackException)
            {
                return Encoding.GetEncoding("GBK").GetString(rawBytes);
            }
        }

        private static List<List<string>> ParseCsvText(string text)
        {
            var rows = new List<List<string>>();
            if (string.IsNullOrEmpty(text))
                return rows;

            var currentRow = new List<string>();
            var field = new StringBuilder();
            var inQuotes = false;

            for (var i = 0; i < text.Length; i++)
            {
                var c = text[i];
                if (inQuotes)
                {
                    if (c == '"')
                    {
                        if (i + 1 < text.Length && text[i + 1] == '"')
                        {
                            field.Append('"');
                            i++;
                        }
                        else
                        {
                            inQuotes = false;
                        }
                    }
                    else
                    {
                        field.Append(c);
                    }
                }
                else
                {
                    if (c == '"')
                    {
                        inQuotes = true;
                    }
                    else if (c == ',')
                    {
                        currentRow.Add(field.ToString());
                        field.Clear();
                    }
                    else if (c == '\r')
                    {
                        currentRow.Add(field.ToString());
                        field.Clear();
                        if (!IsRowEmpty(currentRow))
                            rows.Add(currentRow);
                        currentRow = new List<string>();
                        if (i + 1 < text.Length && text[i + 1] == '\n')
                            i++;
                    }
                    else if (c == '\n')
                    {
                        currentRow.Add(field.ToString());
                        field.Clear();
                        if (!IsRowEmpty(currentRow))
                            rows.Add(currentRow);
                        currentRow = new List<string>();
                    }
                    else
                    {
                        field.Append(c);
                    }
                }
            }

            currentRow.Add(field.ToString());
            if (!IsRowEmpty(currentRow))
                rows.Add(currentRow);

            return rows;
        }

        private static bool IsRowEmpty(List<string> row)
        {
            for (var i = 0; i < row.Count; i++)
            {
                if (!string.IsNullOrWhiteSpace(row[i]))
                    return false;
            }
            return true;
        }

        private static List<string> ReadXlsxSharedStrings(ZipArchive archive)
        {
            var list = new List<string>();
            var entry = archive.GetEntry("xl/sharedStrings.xml");
            if (entry == null)
                return list;

            using (var stream = entry.Open())
            {
                var doc = XDocument.Load(stream);
                XNamespace ns = doc.Root != null ? doc.Root.Name.Namespace : XNamespace.None;
                foreach (var si in doc.Descendants(ns + "si"))
                {
                    var sb = new StringBuilder();
                    foreach (var t in si.Descendants(ns + "t"))
                        sb.Append(t.Value);
                    list.Add(sb.ToString());
                }
            }

            return list;
        }

        private static string ResolveFirstWorksheetPath(ZipArchive archive)
        {
            var fallback = "xl/worksheets/sheet1.xml";
            var workbookEntry = archive.GetEntry("xl/workbook.xml");
            var relsEntry = archive.GetEntry("xl/_rels/workbook.xml.rels");
            if (workbookEntry == null || relsEntry == null)
                return fallback;

            try
            {
                string firstRelId = null;
                using (var wbStream = workbookEntry.Open())
                {
                    var wbDoc = XDocument.Load(wbStream);
                    XNamespace ns = wbDoc.Root != null ? wbDoc.Root.Name.Namespace : XNamespace.None;
                    XNamespace rNs = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
                    var sheet = wbDoc.Descendants(ns + "sheet");
                    foreach (var el in sheet)
                    {
                        var attr = el.Attribute(rNs + "id");
                        if (attr != null)
                        {
                            firstRelId = attr.Value;
                            break;
                        }
                    }
                }

                if (string.IsNullOrEmpty(firstRelId))
                    return fallback;

                using (var relsStream = relsEntry.Open())
                {
                    var relsDoc = XDocument.Load(relsStream);
                    XNamespace relNs = relsDoc.Root != null ? relsDoc.Root.Name.Namespace : XNamespace.None;
                    foreach (var rel in relsDoc.Descendants(relNs + "Relationship"))
                    {
                        var idAttr = rel.Attribute("Id");
                        var targetAttr = rel.Attribute("Target");
                        if (idAttr != null && targetAttr != null && string.Equals(idAttr.Value, firstRelId, StringComparison.Ordinal))
                        {
                            var target = targetAttr.Value.Replace('\\', '/').TrimStart('/');
                            if (!target.StartsWith("xl/", StringComparison.OrdinalIgnoreCase))
                                target = "xl/" + target;
                            return target;
                        }
                    }
                }
            }
            catch
            {
                return fallback;
            }

            return fallback;
        }

        private static int ParseColumnIndex(string cellRef)
        {
            if (string.IsNullOrEmpty(cellRef))
                return -1;

            var col = 0;
            var hasLetter = false;
            for (var i = 0; i < cellRef.Length; i++)
            {
                var c = cellRef[i];
                if (c >= 'A' && c <= 'Z')
                {
                    col = col * 26 + (c - 'A' + 1);
                    hasLetter = true;
                }
                else if (c >= 'a' && c <= 'z')
                {
                    col = col * 26 + (c - 'a' + 1);
                    hasLetter = true;
                }
                else
                {
                    break;
                }
            }

            return hasLetter ? col - 1 : -1;
        }

        private static string ReadXlsxCellValue(XElement cellEl, XNamespace ns, List<string> sharedStrings)
        {
            var typeAttr = cellEl.Attribute("t");
            var cellType = typeAttr != null ? typeAttr.Value : string.Empty;

            if (cellType == "inlineStr")
            {
                var sb = new StringBuilder();
                foreach (var t in cellEl.Descendants(ns + "t"))
                    sb.Append(t.Value);
                return sb.ToString();
            }

            var vEl = cellEl.Element(ns + "v");
            if (vEl == null)
                return string.Empty;

            var raw = vEl.Value ?? string.Empty;
            if (cellType == "s")
            {
                int idx;
                if (int.TryParse(raw, out idx) && idx >= 0 && idx < sharedStrings.Count)
                    return sharedStrings[idx];
                return string.Empty;
            }

            if (cellType == "b")
                return raw == "1" ? "1" : "0";

            return raw;
        }

        private static List<ProtocolRuleConfig> ParseRowsToRules(List<List<string>> rows)
        {
            var rules = new List<ProtocolRuleConfig>();
            if (rows == null || rows.Count < 2)
                return rules;

            var colMap = BuildColumnMap(rows[0]);
            var rulesByName = new Dictionary<string, ProtocolRuleConfig>(StringComparer.OrdinalIgnoreCase);
            ProtocolRuleConfig lastRule = null;

            for (var i = 1; i < rows.Count; i++)
            {
                var row = rows[i];
                if (IsRowEmpty(row))
                    continue;

                var ruleName = GetCell(row, colMap, "name").Trim();
                ProtocolRuleConfig currentRule;

                if (string.IsNullOrEmpty(ruleName))
                {
                    currentRule = lastRule;
                    if (currentRule == null)
                        continue;
                }
                else
                {
                    if (!rulesByName.TryGetValue(ruleName, out currentRule))
                    {
                        currentRule = new ProtocolRuleConfig
                        {
                            Name = ruleName,
                            Enabled = ParseBool(GetCell(row, colMap, "enabled"), true),
                            Direction = ProtocolRuleConfig.NormalizeDirection(GetCell(row, colMap, "direction")),
                            MatchPattern = GetCell(row, colMap, "pattern").Trim(),
                            FixedLength = ParseInt(GetCell(row, colMap, "fixedlen"), 0),
                            LengthByteOffset = ParseInt(GetCell(row, colMap, "lenoffset"), -1),
                            LengthExtraBytes = ParseInt(GetCell(row, colMap, "lenextra"), 0),
                            TailHex = GetCell(row, colMap, "tail").Trim(),
                            ChecksumModeIndex = ParseChecksumModeIndex(GetCell(row, colMap, "checksum")),
                            ChecksumStartOffset = Math.Max(0, ParseInt(GetCell(row, colMap, "crcstart"), 0)),
                            Fields = new List<ProtocolFieldConfig>()
                        };
                        rulesByName[ruleName] = currentRule;
                        rules.Add(currentRule);
                    }
                    lastRule = currentRule;
                }

                var fieldName = GetCell(row, colMap, "fieldname").Trim();
                var offsetText = GetCell(row, colMap, "fieldoffset").Trim();
                if (!string.IsNullOrEmpty(fieldName) || !string.IsNullOrEmpty(offsetText))
                {
                    var field = new ProtocolFieldConfig
                    {
                        Name = string.IsNullOrEmpty(fieldName) ? ("字段" + offsetText) : fieldName,
                        ByteOffset = Math.Max(0, ParseInt(offsetText, 0)),
                        ByteLength = ParseInt(GetCell(row, colMap, "fieldlen"), 1),
                        DataType = NormalizeDataType(GetCell(row, colMap, "fieldtype")),
                        Endian = NormalizeEndian(GetCell(row, colMap, "endian")),
                        BitRange = GetCell(row, colMap, "bitrange").Trim(),
                        Scale = ParseDouble(GetCell(row, colMap, "scale"), 1.0),
                        Offset = ParseDouble(GetCell(row, colMap, "valoffset"), 0.0),
                        Unit = GetCell(row, colMap, "unit").Trim(),
                        EnumMap = GetCell(row, colMap, "enummap").Trim()
                    };
                    currentRule.Fields.Add(field);
                }
            }

            return rules;
        }

        private static Dictionary<string, int> BuildColumnMap(List<string> headerRow)
        {
            var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (var i = 0; i < headerRow.Count; i++)
            {
                var h = (headerRow[i] ?? string.Empty).Trim().ToLowerInvariant();
                if (h.Length == 0)
                    continue;

                if (h == "协议名" || h == "协议名称" || h == "rule" || h == "name" || h == "rulename")
                    SetCol(map, "name", i);
                else if (h == "启用" || h == "enabled")
                    SetCol(map, "enabled", i);
                else if (h == "方向" || h == "dir" || h == "direction")
                    SetCol(map, "direction", i);
                else if (h == "帧特征hex" || h == "帧特征" || h == "帧头" || h == "matchpattern" || h == "pattern" || h == "header")
                    SetCol(map, "pattern", i);
                else if (h == "固定帧长" || h == "帧长" || h == "fixedlength" || h == "fixedlen")
                    SetCol(map, "fixedlen", i);
                else if (h == "长度字节偏移" || h == "长度偏移" || h == "lengthbyteoffset" || h == "lenoffset")
                    SetCol(map, "lenoffset", i);
                else if (h == "长度附加字节" || h == "附加字节" || h == "lengthextrabytes" || h == "lenextra")
                    SetCol(map, "lenextra", i);
                else if (h == "帧尾hex" || h == "帧尾" || h == "tailhex" || h == "tail")
                    SetCol(map, "tail", i);
                else if (h == "校验算法" || h == "校验" || h == "checksum" || h == "checksummode" || h == "crc")
                    SetCol(map, "checksum", i);
                else if (h == "校验起始偏移" || h == "校验起始" || h == "checksumstartoffset" || h == "crcstart")
                    SetCol(map, "crcstart", i);
                else if (h == "字段名" || h == "字段名称" || h == "fieldname" || h == "field")
                    SetCol(map, "fieldname", i);
                else if (h == "字节偏移" || h == "byteoffset" || h == "fieldoffset")
                    SetCol(map, "fieldoffset", i);
                else if (h == "字节长度" || h == "长度" || h == "bytelength" || h == "length" || h == "fieldlen")
                    SetCol(map, "fieldlen", i);
                else if (h == "数据类型" || h == "类型" || h == "datatype" || h == "type")
                    SetCol(map, "fieldtype", i);
                else if (h == "字节序" || h == "大小端" || h == "endian")
                    SetCol(map, "endian", i);
                else if (h == "位范围" || h == "位域" || h == "bitrange" || h == "bits")
                    SetCol(map, "bitrange", i);
                else if (h == "系数" || h == "比例" || h == "scale")
                    SetCol(map, "scale", i);
                else if (h == "偏移" || h == "偏置" || h == "offset" || h == "valoffset")
                {
                    if (!map.ContainsKey("valoffset"))
                        map["valoffset"] = i;
                }
                else if (h == "单位" || h == "unit")
                    SetCol(map, "unit", i);
                else if (h == "枚举映射" || h == "枚举" || h == "enummap" || h == "enum")
                    SetCol(map, "enummap", i);
            }
            return map;
        }

        private static void SetCol(Dictionary<string, int> map, string key, int index)
        {
            if (!map.ContainsKey(key))
                map[key] = index;
        }

        private static string GetCell(List<string> row, Dictionary<string, int> map, string key)
        {
            int idx;
            if (!map.TryGetValue(key, out idx) || idx < 0 || idx >= row.Count)
                return string.Empty;
            return row[idx] ?? string.Empty;
        }

        private static bool ParseBool(string text, bool defaultValue)
        {
            if (string.IsNullOrWhiteSpace(text))
                return defaultValue;
            var t = text.Trim().ToLowerInvariant();
            if (t == "1" || t == "true" || t == "yes" || t == "y" || t == "是" || t == "启用")
                return true;
            if (t == "0" || t == "false" || t == "no" || t == "n" || t == "否" || t == "禁用")
                return false;
            return defaultValue;
        }

        private static int ParseInt(string text, int defaultValue)
        {
            if (string.IsNullOrWhiteSpace(text))
                return defaultValue;
            double d;
            if (double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out d))
                return (int)Math.Round(d);
            return defaultValue;
        }

        private static double ParseDouble(string text, double defaultValue)
        {
            if (string.IsNullOrWhiteSpace(text))
                return defaultValue;
            double d;
            if (double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out d))
                return d;
            return defaultValue;
        }

        private static string NormalizeDataType(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return "uint8";
            var t = text.Trim().ToLowerInvariant();
            switch (t)
            {
                case "uint8":
                case "u8":
                case "byte":
                    return "uint8";
                case "int8":
                case "i8":
                case "sbyte":
                    return "int8";
                case "uint16":
                case "u16":
                    return "uint16";
                case "int16":
                case "i16":
                    return "int16";
                case "uint32":
                case "u32":
                    return "uint32";
                case "int32":
                case "i32":
                    return "int32";
                case "float":
                case "float32":
                case "f32":
                    return "float32";
                case "hex":
                    return "hex";
                case "ascii":
                case "string":
                case "str":
                    return "ascii";
                case "bit":
                case "bits":
                    return "bit";
                default:
                    return "uint8";
            }
        }

        private static string NormalizeEndian(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return "BE";
            var t = text.Trim().ToUpperInvariant();
            if (t == "LE" || t == "小端" || t == "LITTLE")
                return "LE";
            return "BE";
        }

        public static int ParseChecksumModeIndex(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return 0;

            var t = text.Trim();
            int numeric;
            if (int.TryParse(t, out numeric) && numeric >= 0 && numeric <= 7)
                return numeric;

            var upper = t.ToUpperInvariant();
            if (upper.Contains("MODBUS") && (upper.Contains("高") || upper.Contains("HI")))
                return 2;
            if (upper.Contains("MODBUS") || upper == "CRC16低" || upper == "CRC16-LOW")
                return 1;
            if (upper == "CRC16高" || upper == "CRC16-HIGH")
                return 2;
            if (upper.Contains("CCITT"))
                return 3;
            if (upper.Contains("XOR") || upper.Contains("异或"))
                return 4;
            if (upper.Contains("SUM") || upper.Contains("累加"))
                return 5;
            if (upper.Contains("LRC"))
                return 6;
            if (upper.Contains("CRC32"))
                return 7;

            return 0;
        }
    }
}
