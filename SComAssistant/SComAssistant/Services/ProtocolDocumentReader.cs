using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Xml.Linq;

namespace SComAssistant.Services
{
    public sealed class AttachedImageItem
    {
        public string DisplayName { get; set; }
        public string MimeType { get; set; }
        public string DataUri { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }

        public override string ToString()
        {
            return string.Format("{0} ({1}×{2})", DisplayName ?? "截图", Width, Height);
        }
    }

    public static class ProtocolDocumentReader
    {
        public static string ExtractTextFromFile(string filePath, int maxChars = 60000)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("文件路径不能为空。", "filePath");

            if (!File.Exists(filePath))
                throw new FileNotFoundException("找不到指定文件。", filePath);

            var ext = (Path.GetExtension(filePath) ?? string.Empty).ToLowerInvariant();
            string content;
            if (ext == ".xlsx")
                content = ExtractXlsxText(filePath);
            else if (ext == ".docx")
                content = ExtractDocxText(filePath);
            else if (ext == ".csv" || ext == ".txt" || ext == ".md" || ext == ".json" || ext == ".log")
                content = DecodeTextBytes(File.ReadAllBytes(filePath));
            else
                throw new NotSupportedException("不支持的文档格式：" + ext + "（支持 .xlsx / .docx / .csv / .txt / .md / .json）");

            if (maxChars > 0 && content.Length > maxChars)
                content = content.Substring(0, maxChars) + "\r\n...(内容过长，已截断)";

            return content;
        }

        public static AttachedImageItem LoadImageFromFile(string filePath, int maxEdge = 1920)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("图片路径不能为空。", "filePath");
            if (!File.Exists(filePath))
                throw new FileNotFoundException("找不到图片文件。", filePath);

            using (var raw = Image.FromFile(filePath))
            {
                return LoadImageFromBitmap(raw, Path.GetFileName(filePath), maxEdge);
            }
        }

        public static AttachedImageItem LoadImageFromBitmap(Image image, string displayName, int maxEdge = 1920)
        {
            if (image == null)
                throw new ArgumentNullException("image");

            var targetW = image.Width;
            var targetH = image.Height;
            if (maxEdge > 0 && (targetW > maxEdge || targetH > maxEdge))
            {
                var scale = Math.Min((double)maxEdge / targetW, (double)maxEdge / targetH);
                targetW = Math.Max(1, (int)Math.Round(targetW * scale));
                targetH = Math.Max(1, (int)Math.Round(targetH * scale));
            }

            using (var resized = new Bitmap(targetW, targetH))
            using (var ms = new MemoryStream())
            {
                using (var g = Graphics.FromImage(resized))
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.SmoothingMode = SmoothingMode.HighQuality;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.DrawImage(image, new Rectangle(0, 0, targetW, targetH));
                }

                resized.Save(ms, ImageFormat.Png);
                var base64 = Convert.ToBase64String(ms.ToArray());
                return new AttachedImageItem
                {
                    DisplayName = string.IsNullOrWhiteSpace(displayName) ? "剪贴板截图" : displayName,
                    MimeType = "image/png",
                    DataUri = "data:image/png;base64," + base64,
                    Width = targetW,
                    Height = targetH
                };
            }
        }

        private static string ExtractXlsxText(string filePath)
        {
            var sb = new StringBuilder();
            using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (var archive = new ZipArchive(stream, ZipArchiveMode.Read))
            {
                var sharedStrings = ReadXlsxSharedStrings(archive);
                var sheets = ResolveAllWorksheets(archive);

                for (var s = 0; s < sheets.Count; s++)
                {
                    var sheet = sheets[s];
                    var entry = archive.GetEntry(sheet.Item2);
                    if (entry == null)
                        continue;

                    var sheetLines = new List<string>();
                    using (var sheetStream = entry.Open())
                    {
                        var doc = XDocument.Load(sheetStream);
                        XNamespace ns = doc.Root != null ? doc.Root.Name.Namespace : XNamespace.None;
                        foreach (var rowEl in doc.Descendants(ns + "row"))
                        {
                            var cells = new List<string>();
                            var nextCol = 0;
                            foreach (var cellEl in rowEl.Elements(ns + "c"))
                            {
                                var refAttr = cellEl.Attribute("r");
                                var colIdx = refAttr != null ? ParseColumnIndex(refAttr.Value) : nextCol;
                                if (colIdx < 0)
                                    colIdx = nextCol;

                                while (cells.Count <= colIdx)
                                    cells.Add(string.Empty);

                                var val = ReadXlsxCellValue(cellEl, ns, sharedStrings);
                                val = val.Replace("\r\n", " ").Replace("\n", " ").Replace("\r", " ").Trim();
                                cells[colIdx] = val;
                                nextCol = colIdx + 1;
                            }

                            var lastNonEmpty = cells.Count - 1;
                            while (lastNonEmpty >= 0 && string.IsNullOrEmpty(cells[lastNonEmpty]))
                                lastNonEmpty--;

                            if (lastNonEmpty >= 0)
                            {
                                var trimmed = cells.GetRange(0, lastNonEmpty + 1);
                                sheetLines.Add(string.Join(" | ", trimmed.ToArray()));
                            }
                        }
                    }

                    if (sheetLines.Count > 0)
                    {
                        if (sb.Length > 0)
                            sb.AppendLine();
                        sb.Append("=== 工作表: ").Append(sheet.Item1).AppendLine(" ===");
                        for (var i = 0; i < sheetLines.Count; i++)
                            sb.AppendLine(sheetLines[i]);
                    }
                }
            }

            return sb.ToString().TrimEnd();
        }

        private static string ExtractDocxText(string filePath)
        {
            var sb = new StringBuilder();
            using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (var archive = new ZipArchive(stream, ZipArchiveMode.Read))
            {
                var docEntry = archive.GetEntry("word/document.xml");
                if (docEntry == null)
                    throw new InvalidDataException("Word 文档中未找到 word/document.xml。");

                using (var docStream = docEntry.Open())
                {
                    var doc = XDocument.Load(docStream);
                    XNamespace w = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";
                    var body = doc.Root != null ? doc.Root.Element(w + "body") : null;
                    if (body == null)
                        return string.Empty;

                    foreach (var node in body.Elements())
                    {
                        if (node.Name == w + "p")
                        {
                            var para = ReadDocxParagraph(node, w);
                            if (para.Length > 0)
                                sb.AppendLine(para);
                        }
                        else if (node.Name == w + "tbl")
                        {
                            sb.AppendLine("[表格]");
                            foreach (var tr in node.Elements(w + "tr"))
                            {
                                var rowCells = new List<string>();
                                foreach (var tc in tr.Elements(w + "tc"))
                                {
                                    var cellParts = new List<string>();
                                    foreach (var p in tc.Elements(w + "p"))
                                    {
                                        var pText = ReadDocxParagraph(p, w);
                                        if (pText.Length > 0)
                                            cellParts.Add(pText);
                                    }
                                    rowCells.Add(string.Join(" ", cellParts.ToArray()));
                                }

                                if (rowCells.Count > 0)
                                    sb.AppendLine(string.Join(" | ", rowCells.ToArray()));
                            }
                            sb.AppendLine("[/表格]");
                        }
                    }
                }
            }

            return sb.ToString().TrimEnd();
        }

        private static string ReadDocxParagraph(XElement pElement, XNamespace w)
        {
            var sb = new StringBuilder();
            foreach (var desc in pElement.Descendants())
            {
                if (desc.Name == w + "t")
                    sb.Append(desc.Value);
                else if (desc.Name == w + "tab")
                    sb.Append('\t');
                else if (desc.Name == w + "br" || desc.Name == w + "cr")
                    sb.Append(' ');
            }
            return sb.ToString().Trim();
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

        private static List<Tuple<string, string>> ResolveAllWorksheets(ZipArchive archive)
        {
            var result = new List<Tuple<string, string>>();
            var workbookEntry = archive.GetEntry("xl/workbook.xml");
            var relsEntry = archive.GetEntry("xl/_rels/workbook.xml.rels");

            if (workbookEntry != null && relsEntry != null)
            {
                try
                {
                    var relTargets = new Dictionary<string, string>(StringComparer.Ordinal);
                    using (var relsStream = relsEntry.Open())
                    {
                        var relsDoc = XDocument.Load(relsStream);
                        XNamespace relNs = relsDoc.Root != null ? relsDoc.Root.Name.Namespace : XNamespace.None;
                        foreach (var rel in relsDoc.Descendants(relNs + "Relationship"))
                        {
                            var idAttr = rel.Attribute("Id");
                            var targetAttr = rel.Attribute("Target");
                            if (idAttr != null && targetAttr != null)
                            {
                                var target = targetAttr.Value.Replace('\\', '/').TrimStart('/');
                                if (!target.StartsWith("xl/", StringComparison.OrdinalIgnoreCase))
                                    target = "xl/" + target;
                                relTargets[idAttr.Value] = target;
                            }
                        }
                    }

                    using (var wbStream = workbookEntry.Open())
                    {
                        var wbDoc = XDocument.Load(wbStream);
                        XNamespace ns = wbDoc.Root != null ? wbDoc.Root.Name.Namespace : XNamespace.None;
                        XNamespace rNs = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
                        foreach (var sheetEl in wbDoc.Descendants(ns + "sheet"))
                        {
                            var nameAttr = sheetEl.Attribute("name");
                            var ridAttr = sheetEl.Attribute(rNs + "id");
                            if (ridAttr == null)
                                continue;

                            string targetPath;
                            if (relTargets.TryGetValue(ridAttr.Value, out targetPath))
                            {
                                var sheetName = nameAttr != null ? nameAttr.Value : "Sheet";
                                result.Add(Tuple.Create(sheetName, targetPath));
                            }
                        }
                    }
                }
                catch
                {
                    result.Clear();
                }
            }

            if (result.Count == 0)
            {
                foreach (var entry in archive.Entries)
                {
                    var path = entry.FullName.Replace('\\', '/');
                    if (path.StartsWith("xl/worksheets/sheet", StringComparison.OrdinalIgnoreCase)
                        && path.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
                    {
                        result.Add(Tuple.Create(Path.GetFileNameWithoutExtension(path), path));
                    }
                }
            }

            return result;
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

        private static string DecodeTextBytes(byte[] rawBytes)
        {
            if (rawBytes == null || rawBytes.Length == 0)
                return string.Empty;

            if (rawBytes.Length >= 3 && rawBytes[0] == 0xEF && rawBytes[1] == 0xBB && rawBytes[2] == 0xBF)
                return Encoding.UTF8.GetString(rawBytes, 3, rawBytes.Length - 3);

            try
            {
                return new UTF8Encoding(false, true).GetString(rawBytes);
            }
            catch (DecoderFallbackException)
            {
                return Encoding.GetEncoding("GBK").GetString(rawBytes);
            }
        }
    }
}
