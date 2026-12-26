using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using SComAssistant.Models;
using SComAssistant.Utils;

namespace SComAssistant.Services
{
    public enum ProtocolChecksumStatus
    {
        None = 0,
        Valid = 1,
        Invalid = 2
    }

    public sealed class ProtocolFieldResult
    {
        public string Name { get; set; }
        public string RawHex { get; set; }
        public string FormattedValue { get; set; }
        public double? NumericValue { get; set; }
        public bool IsOutOfBounds { get; set; }
    }

    public sealed class ProtocolParseResult
    {
        public DateTime Timestamp { get; set; }
        public string Direction { get; set; }
        public string RuleName { get; set; }
        public byte[] RawFrame { get; set; }
        public string RawHex { get; set; }
        public ProtocolChecksumStatus ChecksumStatus { get; set; }
        public string ExpectedChecksumHex { get; set; }
        public string ActualChecksumHex { get; set; }
        public List<ProtocolFieldResult> Fields { get; set; }
        public string Summary { get; set; }
        public string InlineLine { get; set; }
        public string DetailText { get; set; }

        public ProtocolParseResult()
        {
            Direction = "RX";
            RuleName = string.Empty;
            RawFrame = new byte[0];
            RawHex = string.Empty;
            ExpectedChecksumHex = string.Empty;
            ActualChecksumHex = string.Empty;
            Fields = new List<ProtocolFieldResult>();
            Summary = string.Empty;
            InlineLine = string.Empty;
            DetailText = string.Empty;
        }
    }

    public sealed class ProtocolParser
    {
        private const int MaxBufferBytes = 8192;
        private const int MaxFrameBytes = 2048;

        private sealed class CompiledField
        {
            public string Name;
            public int ByteOffset;
            public int ByteLength;
            public string DataType;
            public bool IsLittleEndian;
            public string BitRange;
            public bool HasBitRange;
            public int BitStart;
            public int BitEnd;
            public double Scale;
            public double Offset;
            public string Unit;
            public Dictionary<long, string> EnumMap;
        }

        private sealed class CompiledRule
        {
            public string Name;
            public string Direction;
            public byte?[] Mask;
            public int FixedLength;
            public int LengthByteOffset;
            public int LengthExtraBytes;
            public byte[] TailBytes;
            public ChecksumMode ChecksumMode;
            public int ChecksumLength;
            public int ChecksumStartOffset;
            public List<CompiledField> Fields;

            public bool MatchesDirection(string direction)
            {
                if (Direction == "ALL")
                    return true;
                if (string.Equals(direction, "AUTO", StringComparison.OrdinalIgnoreCase))
                    return Direction == "TX";
                return string.Equals(Direction, direction, StringComparison.OrdinalIgnoreCase);
            }

            public bool IsGapOnly
            {
                get
                {
                    return FixedLength <= 0 && LengthByteOffset < 0 && (TailBytes == null || TailBytes.Length == 0);
                }
            }
        }

        private readonly List<CompiledRule> compiledRules = new List<CompiledRule>();
        private readonly List<byte> rxBuffer = new List<byte>(256);
        private DateTime lastRxTimestamp = DateTime.MinValue;
        private int maxMaskLength;
        private bool hasEmptyMaskRxRule;

        public int ActiveRuleCount
        {
            get { return compiledRules.Count; }
        }

        public void SetRules(IEnumerable<ProtocolRuleConfig> rules)
        {
            compiledRules.Clear();
            maxMaskLength = 0;
            hasEmptyMaskRxRule = false;

            if (rules == null)
                return;

            foreach (var rule in rules)
            {
                if (rule == null || !rule.Enabled)
                    continue;

                var compiled = CompileRule(rule);
                if (compiled == null)
                    continue;

                compiledRules.Add(compiled);
                if (compiled.MatchesDirection("RX"))
                {
                    if (compiled.Mask.Length == 0)
                        hasEmptyMaskRxRule = true;
                    else if (compiled.Mask.Length > maxMaskLength)
                        maxMaskLength = compiled.Mask.Length;
                }
            }
        }

        public void Reset()
        {
            rxBuffer.Clear();
            lastRxTimestamp = DateTime.MinValue;
        }

        public List<ProtocolParseResult> FeedRx(byte[] data, DateTime timestamp, int frameGapMs = 35)
        {
            var results = new List<ProtocolParseResult>();
            if (data == null || data.Length == 0)
                return results;

            if (compiledRules.Count == 0)
                return results;

            if (rxBuffer.Count > 0 && lastRxTimestamp != DateTime.MinValue && frameGapMs > 0)
            {
                if ((timestamp - lastRxTimestamp).TotalMilliseconds > frameGapMs)
                    FlushBufferAsGapFrame(lastRxTimestamp, results);
            }

            if (rxBuffer.Count + data.Length > MaxBufferBytes)
            {
                var drop = (rxBuffer.Count + data.Length) - MaxBufferBytes;
                if (drop >= rxBuffer.Count)
                    rxBuffer.Clear();
                else
                    rxBuffer.RemoveRange(0, drop);
            }

            rxBuffer.AddRange(data);
            lastRxTimestamp = timestamp;

            ExtractCompleteFrames(timestamp, results);
            return results;
        }

        public List<ProtocolParseResult> FlushRxTimeout(DateTime now, int frameGapMs = 35)
        {
            var results = new List<ProtocolParseResult>();
            if (rxBuffer.Count == 0 || lastRxTimestamp == DateTime.MinValue || frameGapMs <= 0)
                return results;

            if ((now - lastRxTimestamp).TotalMilliseconds > frameGapMs)
            {
                FlushBufferAsGapFrame(lastRxTimestamp, results);
                lastRxTimestamp = DateTime.MinValue;
            }

            return results;
        }

        public ProtocolParseResult ParseSingleFrame(byte[] frame, string direction, DateTime timestamp)
        {
            if (frame == null || frame.Length == 0 || compiledRules.Count == 0)
                return null;

            var rule = FindBestRuleForSingleFrame(frame, direction);
            if (rule == null)
                return null;

            return DecodeWithRule(rule, frame, direction, timestamp);
        }

        private void FlushBufferAsGapFrame(DateTime timestamp, List<ProtocolParseResult> results)
        {
            if (rxBuffer.Count == 0)
                return;

            var snapshot = rxBuffer.ToArray();
            rxBuffer.Clear();

            var parsed = ParseSingleFrame(snapshot, "RX", timestamp);
            if (parsed != null)
                results.Add(parsed);
        }

        private void ExtractCompleteFrames(DateTime timestamp, List<ProtocolParseResult> results)
        {
            while (rxBuffer.Count > 0)
            {
                var waitingForMore = false;
                var matchedAndConsumed = false;

                for (var r = 0; r < compiledRules.Count; r++)
                {
                    var rule = compiledRules[r];
                    if (!rule.MatchesDirection("RX"))
                        continue;

                    if (!MatchesMaskAt(rxBuffer, 0, rule.Mask))
                        continue;

                    int expectedLen;
                    var frameState = TryGetExpectedLength(rule, rxBuffer, out expectedLen);
                    if (frameState == FrameLengthState.NeedMoreData)
                    {
                        waitingForMore = true;
                        continue;
                    }
                    if (frameState == FrameLengthState.GapOnly)
                    {
                        waitingForMore = true;
                        continue;
                    }
                    if (frameState == FrameLengthState.InvalidLength)
                    {
                        continue;
                    }

                    if (rxBuffer.Count >= expectedLen)
                    {
                        var frame = new byte[expectedLen];
                        rxBuffer.CopyTo(0, frame, 0, expectedLen);
                        rxBuffer.RemoveRange(0, expectedLen);
                        results.Add(DecodeWithRule(rule, frame, "RX", timestamp));
                        matchedAndConsumed = true;
                        break;
                    }

                    waitingForMore = true;
                }

                if (matchedAndConsumed)
                    continue;

                if (waitingForMore)
                    break;

                if (IsPartialPrefixAt(rxBuffer, 0))
                    break;

                if (hasEmptyMaskRxRule)
                    break;

                var nextPos = FindNextCandidateOffset(1);
                if (nextPos < 0)
                {
                    var keep = Math.Max(0, maxMaskLength - 1);
                    if (rxBuffer.Count > keep)
                        rxBuffer.RemoveRange(0, rxBuffer.Count - keep);
                    break;
                }

                rxBuffer.RemoveRange(0, nextPos);
            }
        }

        private int FindNextCandidateOffset(int startOffset)
        {
            for (var offset = startOffset; offset < rxBuffer.Count; offset++)
            {
                for (var r = 0; r < compiledRules.Count; r++)
                {
                    var rule = compiledRules[r];
                    if (!rule.MatchesDirection("RX") || rule.Mask.Length == 0)
                        continue;

                    if (MatchesMaskPrefixAt(rxBuffer, offset, rule.Mask))
                        return offset;
                }
            }
            return -1;
        }

        private bool IsPartialPrefixAt(List<byte> buffer, int offset)
        {
            var available = buffer.Count - offset;
            if (available <= 0)
                return false;

            for (var r = 0; r < compiledRules.Count; r++)
            {
                var rule = compiledRules[r];
                if (!rule.MatchesDirection("RX") || rule.Mask.Length == 0)
                    continue;

                if (available < rule.Mask.Length && MatchesMaskPrefixAt(buffer, offset, rule.Mask))
                    return true;
            }
            return false;
        }

        private CompiledRule FindBestRuleForSingleFrame(byte[] frame, string direction)
        {
            CompiledRule best = null;
            var bestScore = -1;

            for (var r = 0; r < compiledRules.Count; r++)
            {
                var rule = compiledRules[r];
                if (!rule.MatchesDirection(direction))
                    continue;

                if (frame.Length < rule.Mask.Length)
                    continue;

                if (!MatchesMaskAt(frame, 0, rule.Mask))
                    continue;

                if (rule.FixedLength > 0 && frame.Length != rule.FixedLength)
                    continue;

                if (rule.FixedLength <= 0 && rule.LengthByteOffset >= 0)
                {
                    if (frame.Length <= rule.LengthByteOffset)
                        continue;
                    var expected = frame[rule.LengthByteOffset] + rule.LengthExtraBytes;
                    if (frame.Length != expected)
                        continue;
                }

                if (rule.FixedLength <= 0 && rule.LengthByteOffset < 0 && rule.TailBytes != null && rule.TailBytes.Length > 0)
                {
                    if (!EndsWith(frame, rule.TailBytes))
                        continue;
                }

                var score = rule.Mask.Length * 10 + (rule.FixedLength > 0 ? 5 : 0);
                if (score > bestScore)
                {
                    bestScore = score;
                    best = rule;
                }
            }

            return best;
        }

        private enum FrameLengthState
        {
            Ready,
            NeedMoreData,
            InvalidLength,
            GapOnly
        }

        private static FrameLengthState TryGetExpectedLength(CompiledRule rule, List<byte> buffer, out int expectedLen)
        {
            expectedLen = 0;

            if (rule.FixedLength > 0)
            {
                if (rule.FixedLength > MaxFrameBytes)
                    return FrameLengthState.InvalidLength;
                expectedLen = rule.FixedLength;
                return FrameLengthState.Ready;
            }

            if (rule.LengthByteOffset >= 0)
            {
                if (buffer.Count <= rule.LengthByteOffset)
                    return FrameLengthState.NeedMoreData;

                var len = buffer[rule.LengthByteOffset] + rule.LengthExtraBytes;
                var minLen = Math.Max(rule.Mask.Length, rule.LengthByteOffset + 1);
                if (len < minLen || len > MaxFrameBytes)
                    return FrameLengthState.InvalidLength;

                expectedLen = len;
                return FrameLengthState.Ready;
            }

            if (rule.TailBytes != null && rule.TailBytes.Length > 0)
            {
                var startSearch = rule.Mask.Length;
                var tailIdx = IndexOfBytes(buffer, rule.TailBytes, startSearch);
                if (tailIdx >= 0)
                {
                    expectedLen = tailIdx + rule.TailBytes.Length;
                    return FrameLengthState.Ready;
                }

                if (buffer.Count > MaxFrameBytes)
                    return FrameLengthState.InvalidLength;

                return FrameLengthState.NeedMoreData;
            }

            return FrameLengthState.GapOnly;
        }

        private static bool MatchesMaskAt(IList<byte> data, int offset, byte?[] mask)
        {
            if (mask == null || mask.Length == 0)
                return true;
            if (data.Count - offset < mask.Length)
                return false;

            for (var i = 0; i < mask.Length; i++)
            {
                if (mask[i].HasValue && data[offset + i] != mask[i].Value)
                    return false;
            }
            return true;
        }

        private static bool MatchesMaskPrefixAt(IList<byte> data, int offset, byte?[] mask)
        {
            var available = data.Count - offset;
            if (available <= 0)
                return false;

            var checkLen = Math.Min(available, mask.Length);
            for (var i = 0; i < checkLen; i++)
            {
                if (mask[i].HasValue && data[offset + i] != mask[i].Value)
                    return false;
            }
            return true;
        }

        private static int IndexOfBytes(List<byte> haystack, byte[] needle, int startIndex)
        {
            if (needle == null || needle.Length == 0)
                return -1;
            var limit = haystack.Count - needle.Length;
            for (var i = Math.Max(0, startIndex); i <= limit; i++)
            {
                var matched = true;
                for (var j = 0; j < needle.Length; j++)
                {
                    if (haystack[i + j] != needle[j])
                    {
                        matched = false;
                        break;
                    }
                }
                if (matched)
                    return i;
            }
            return -1;
        }

        private static bool EndsWith(byte[] data, byte[] suffix)
        {
            if (data.Length < suffix.Length)
                return false;
            var start = data.Length - suffix.Length;
            for (var i = 0; i < suffix.Length; i++)
            {
                if (data[start + i] != suffix[i])
                    return false;
            }
            return true;
        }

        private static CompiledRule CompileRule(ProtocolRuleConfig config)
        {
            byte?[] mask;
            try
            {
                mask = string.IsNullOrWhiteSpace(config.MatchPattern)
                    ? new byte?[0]
                    : HexCodec.ParseMask(config.MatchPattern);
            }
            catch
            {
                return null;
            }

            byte[] tailBytes = new byte[0];
            if (!string.IsNullOrWhiteSpace(config.TailHex))
            {
                try
                {
                    tailBytes = HexCodec.Parse(config.TailHex);
                }
                catch
                {
                    return null;
                }
            }

            var modeIndex = (config.ChecksumModeIndex >= 0 && config.ChecksumModeIndex <= 7) ? config.ChecksumModeIndex : 0;
            var mode = (ChecksumMode)modeIndex;
            var checksumLen = mode == ChecksumMode.None ? 0 : ChecksumCalculator.ComputeBytes(new byte[] { 0 }, mode).Length;

            var compiled = new CompiledRule
            {
                Name = string.IsNullOrWhiteSpace(config.Name) ? "未命名协议" : config.Name.Trim(),
                Direction = ProtocolRuleConfig.NormalizeDirection(config.Direction),
                Mask = mask,
                FixedLength = Math.Max(0, config.FixedLength),
                LengthByteOffset = config.LengthByteOffset,
                LengthExtraBytes = Math.Max(0, config.LengthExtraBytes),
                TailBytes = tailBytes,
                ChecksumMode = mode,
                ChecksumLength = checksumLen,
                ChecksumStartOffset = Math.Max(0, config.ChecksumStartOffset),
                Fields = new List<CompiledField>()
            };

            if (config.Fields != null)
            {
                for (var i = 0; i < config.Fields.Count; i++)
                {
                    var field = config.Fields[i];
                    if (field == null)
                        continue;

                    var compiledField = CompileField(field);
                    compiled.Fields.Add(compiledField);
                }
            }

            return compiled;
        }

        private static CompiledField CompileField(ProtocolFieldConfig field)
        {
            var dataType = string.IsNullOrWhiteSpace(field.DataType)
                ? "uint8"
                : field.DataType.Trim().ToLowerInvariant();

            var bitStart = 0;
            var bitEnd = 0;
            var hasBitRange = TryParseBitRange(field.BitRange, out bitStart, out bitEnd);

            var scale = field.Scale;
            if (double.IsNaN(scale) || double.IsInfinity(scale))
                scale = 1.0;

            var offset = field.Offset;
            if (double.IsNaN(offset) || double.IsInfinity(offset))
                offset = 0.0;

            return new CompiledField
            {
                Name = string.IsNullOrWhiteSpace(field.Name) ? ("字段" + field.ByteOffset) : field.Name.Trim(),
                ByteOffset = Math.Max(0, field.ByteOffset),
                ByteLength = field.ByteLength,
                DataType = dataType,
                IsLittleEndian = string.Equals(field.Endian, "LE", StringComparison.OrdinalIgnoreCase),
                BitRange = field.BitRange ?? string.Empty,
                HasBitRange = hasBitRange,
                BitStart = bitStart,
                BitEnd = bitEnd,
                Scale = scale,
                Offset = offset,
                Unit = field.Unit ?? string.Empty,
                EnumMap = ParseEnumMap(field.EnumMap)
            };
        }

        private static bool TryParseBitRange(string text, out int start, out int end)
        {
            start = 0;
            end = 0;
            if (string.IsNullOrWhiteSpace(text))
                return false;

            var trimmed = text.Trim();
            var dash = trimmed.IndexOf('-');
            if (dash < 0)
                dash = trimmed.IndexOf('~');
            if (dash < 0)
                dash = trimmed.IndexOf(':');

            if (dash < 0)
            {
                int single;
                if (int.TryParse(trimmed, out single) && single >= 0 && single < 32)
                {
                    start = single;
                    end = single;
                    return true;
                }
                return false;
            }

            int a, b;
            if (int.TryParse(trimmed.Substring(0, dash).Trim(), out a)
                && int.TryParse(trimmed.Substring(dash + 1).Trim(), out b)
                && a >= 0 && b >= 0 && a < 32 && b < 32)
            {
                start = Math.Min(a, b);
                end = Math.Max(a, b);
                return true;
            }

            return false;
        }

        private static Dictionary<long, string> ParseEnumMap(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return null;

            var map = new Dictionary<long, string>();
            var pairs = text.Split(new char[] { ';', ',', '；', '，' }, StringSplitOptions.RemoveEmptyEntries);
            for (var i = 0; i < pairs.Length; i++)
            {
                var pair = pairs[i].Trim();
                var sep = pair.IndexOf('=');
                if (sep < 0)
                    sep = pair.IndexOf(':');
                if (sep <= 0 || sep >= pair.Length - 1)
                    continue;

                var keyText = pair.Substring(0, sep).Trim();
                var label = pair.Substring(sep + 1).Trim();
                long key;
                if (TryParseLongFlexible(keyText, out key))
                    map[key] = label;
            }

            return map.Count > 0 ? map : null;
        }

        private static bool TryParseLongFlexible(string text, out long value)
        {
            if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
                return long.TryParse(text.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value);
            return long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
        }

        private static ProtocolParseResult DecodeWithRule(CompiledRule rule, byte[] frame, string direction, DateTime timestamp)
        {
            var result = new ProtocolParseResult
            {
                Timestamp = timestamp,
                Direction = string.IsNullOrEmpty(direction) ? "RX" : direction,
                RuleName = rule.Name,
                RawFrame = frame,
                RawHex = HexCodec.Format(frame),
                ChecksumStatus = ProtocolChecksumStatus.None
            };

            if (rule.ChecksumMode != ChecksumMode.None)
            {
                var crcLen = rule.ChecksumLength;
                if (frame.Length > rule.ChecksumStartOffset + crcLen)
                {
                    var payloadLen = frame.Length - rule.ChecksumStartOffset - crcLen;
                    var payload = new byte[payloadLen];
                    Buffer.BlockCopy(frame, rule.ChecksumStartOffset, payload, 0, payloadLen);

                    var expected = ChecksumCalculator.ComputeBytes(payload, rule.ChecksumMode);
                    var actual = new byte[crcLen];
                    Buffer.BlockCopy(frame, frame.Length - crcLen, actual, 0, crcLen);

                    result.ExpectedChecksumHex = HexCodec.Format(expected);
                    result.ActualChecksumHex = HexCodec.Format(actual);

                    var match = expected.Length == actual.Length;
                    for (var i = 0; match && i < expected.Length; i++)
                    {
                        if (expected[i] != actual[i])
                            match = false;
                    }
                    result.ChecksumStatus = match ? ProtocolChecksumStatus.Valid : ProtocolChecksumStatus.Invalid;
                }
                else
                {
                    result.ChecksumStatus = ProtocolChecksumStatus.Invalid;
                }
            }

            var summaryParts = new List<string>(rule.Fields.Count);
            var detail = new StringBuilder();
            detail.Append('[').Append(timestamp.ToString("HH:mm:ss.fff")).Append("] ")
                  .Append(result.Direction).Append(" · ").Append(result.RuleName);

            if (result.ChecksumStatus == ProtocolChecksumStatus.Valid)
                detail.Append(" · 校验✓");
            else if (result.ChecksumStatus == ProtocolChecksumStatus.Invalid)
            {
                detail.Append(" · 校验✗");
                if (!string.IsNullOrEmpty(result.ExpectedChecksumHex))
                    detail.Append("(期望 ").Append(result.ExpectedChecksumHex).Append(", 实际 ").Append(result.ActualChecksumHex).Append(')');
            }

            detail.AppendLine();
            detail.Append("HEX: ").AppendLine(result.RawHex);

            for (var i = 0; i < rule.Fields.Count; i++)
            {
                var fieldResult = DecodeField(rule.Fields[i], frame, rule.ChecksumLength);
                result.Fields.Add(fieldResult);
                summaryParts.Add(fieldResult.Name + "=" + fieldResult.FormattedValue);

                detail.Append("  - ").Append(fieldResult.Name).Append(": ").Append(fieldResult.FormattedValue);
                if (!string.IsNullOrEmpty(fieldResult.RawHex))
                    detail.Append("  [").Append(fieldResult.RawHex).Append(']');
                detail.AppendLine();
            }

            result.Summary = summaryParts.Count > 0 ? string.Join(" | ", summaryParts.ToArray()) : "(无字段定义)";

            var inline = new StringBuilder();
            inline.Append("  ↳ [").Append(result.RuleName).Append("] ").Append(result.Summary);
            if (result.ChecksumStatus == ProtocolChecksumStatus.Valid)
                inline.Append(" | CRC✓");
            else if (result.ChecksumStatus == ProtocolChecksumStatus.Invalid)
            {
                inline.Append(" | CRC✗");
                if (!string.IsNullOrEmpty(result.ExpectedChecksumHex))
                    inline.Append("(期望 ").Append(result.ExpectedChecksumHex).Append(')');
            }

            result.InlineLine = inline.ToString();
            result.DetailText = detail.ToString().TrimEnd();
            return result;
        }

        private static ProtocolFieldResult DecodeField(CompiledField field, byte[] frame, int checksumLen)
        {
            var res = new ProtocolFieldResult
            {
                Name = field.Name,
                RawHex = string.Empty,
                FormattedValue = string.Empty
            };

            var start = field.ByteOffset;
            var requiredLen = GetRequiredByteLength(field, frame.Length, checksumLen);

            if (start < 0 || start >= frame.Length || (requiredLen > 0 && start + requiredLen > frame.Length))
            {
                res.IsOutOfBounds = true;
                res.FormattedValue = "(越界)";
                return res;
            }

            if (requiredLen <= 0)
            {
                res.FormattedValue = string.Empty;
                return res;
            }

            var slice = new byte[requiredLen];
            Buffer.BlockCopy(frame, start, slice, 0, requiredLen);
            res.RawHex = HexCodec.Format(slice);

            switch (field.DataType)
            {
                case "hex":
                    res.FormattedValue = res.RawHex;
                    return res;

                case "ascii":
                    var sb = new StringBuilder(slice.Length);
                    for (var i = 0; i < slice.Length; i++)
                    {
                        var b = slice[i];
                        if (b == 0)
                            break;
                        sb.Append((b >= 32 && b <= 126) ? (char)b : '.');
                    }
                    res.FormattedValue = sb.ToString();
                    return res;

                case "bit":
                    var bitRaw = ReadUnsignedInt(slice, field.IsLittleEndian);
                    if (field.HasBitRange)
                    {
                        var width = field.BitEnd - field.BitStart + 1;
                        var mask = width >= 32 ? 0xFFFFFFFFu : ((1u << width) - 1u);
                        var extracted = (bitRaw >> field.BitStart) & mask;
                        res.NumericValue = extracted;
                        res.FormattedValue = FormatWithEnumOrUnit(field, extracted, extracted);
                    }
                    else if (field.EnumMap != null && field.EnumMap.Count > 0)
                    {
                        var active = new List<string>();
                        foreach (var kv in field.EnumMap)
                        {
                            if (kv.Key >= 0 && kv.Key < 32 && ((bitRaw >> (int)kv.Key) & 1u) != 0)
                                active.Add(kv.Value);
                        }
                        res.NumericValue = bitRaw;
                        res.FormattedValue = active.Count > 0 ? string.Join(",", active.ToArray()) : "无";
                    }
                    else
                    {
                        var bits = Convert.ToString(bitRaw, 2).PadLeft(slice.Length * 8, '0');
                        res.NumericValue = bitRaw;
                        res.FormattedValue = "0b" + bits;
                    }
                    return res;

                case "float32":
                    var fBytes = NormalizeEndian(slice, field.IsLittleEndian);
                    double fVal = BitConverter.ToSingle(fBytes, 0);
                    var scaledF = fVal * field.Scale + field.Offset;
                    res.NumericValue = scaledF;
                    res.FormattedValue = FormatNumeric(scaledF, true) + field.Unit;
                    return res;

                case "uint8":
                    return FormatIntegerResult(res, field, slice[0]);

                case "int8":
                    return FormatIntegerResult(res, field, unchecked((sbyte)slice[0]));

                case "uint16":
                    return FormatIntegerResult(res, field, BitConverter.ToUInt16(NormalizeEndian(slice, field.IsLittleEndian), 0));

                case "int16":
                    return FormatIntegerResult(res, field, BitConverter.ToInt16(NormalizeEndian(slice, field.IsLittleEndian), 0));

                case "uint32":
                    return FormatIntegerResult(res, field, BitConverter.ToUInt32(NormalizeEndian(slice, field.IsLittleEndian), 0));

                case "int32":
                    return FormatIntegerResult(res, field, BitConverter.ToInt32(NormalizeEndian(slice, field.IsLittleEndian), 0));

                default:
                    res.FormattedValue = res.RawHex;
                    return res;
            }
        }

        private static int GetRequiredByteLength(CompiledField field, int frameLen, int checksumLen)
        {
            switch (field.DataType)
            {
                case "uint8":
                case "int8":
                    return 1;
                case "uint16":
                case "int16":
                    return 2;
                case "uint32":
                case "int32":
                case "float32":
                    return 4;
                case "bit":
                    if (field.ByteLength == 1 || field.ByteLength == 2 || field.ByteLength == 4)
                        return field.ByteLength;
                    return 1;
                case "hex":
                case "ascii":
                    if (field.ByteLength <= 0)
                        return Math.Max(0, frameLen - checksumLen - field.ByteOffset);
                    return field.ByteLength;
                default:
                    return Math.Max(1, field.ByteLength);
            }
        }

        private static ProtocolFieldResult FormatIntegerResult(ProtocolFieldResult res, CompiledField field, long rawValue)
        {
            var isScaled = Math.Abs(field.Scale - 1.0) > 1e-12 || Math.Abs(field.Offset) > 1e-12;
            var scaled = rawValue * field.Scale + field.Offset;
            res.NumericValue = scaled;
            res.FormattedValue = FormatWithEnumOrUnit(field, rawValue, scaled, isScaled);
            return res;
        }

        private static string FormatWithEnumOrUnit(CompiledField field, long rawKey, double scaledValue, bool forceDecimal = false)
        {
            if (field.EnumMap != null)
            {
                string label;
                if (field.EnumMap.TryGetValue(rawKey, out label))
                    return label + "(" + rawKey.ToString(CultureInfo.InvariantCulture) + ")";
            }

            if (forceDecimal)
                return FormatNumeric(scaledValue, true) + field.Unit;

            return rawKey.ToString(CultureInfo.InvariantCulture) + field.Unit;
        }

        private static string FormatNumeric(double value, bool isDecimal)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
                return value.ToString(CultureInfo.InvariantCulture);

            if (!isDecimal)
                return Math.Round(value).ToString("0", CultureInfo.InvariantCulture);

            return value.ToString("0.####", CultureInfo.InvariantCulture);
        }

        private static byte[] NormalizeEndian(byte[] slice, bool isLittleEndian)
        {
            if (slice.Length <= 1 || isLittleEndian == BitConverter.IsLittleEndian)
                return slice;

            var copy = new byte[slice.Length];
            for (var i = 0; i < slice.Length; i++)
                copy[i] = slice[slice.Length - 1 - i];
            return copy;
        }

        private static uint ReadUnsignedInt(byte[] slice, bool isLittleEndian)
        {
            if (slice.Length == 1)
                return slice[0];
            if (slice.Length == 2)
                return BitConverter.ToUInt16(NormalizeEndian(slice, isLittleEndian), 0);
            if (slice.Length == 4)
                return BitConverter.ToUInt32(NormalizeEndian(slice, isLittleEndian), 0);
            return slice[0];
        }
    }
}
