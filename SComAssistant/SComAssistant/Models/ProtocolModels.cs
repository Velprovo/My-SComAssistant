using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SComAssistant.Models
{
    public enum ProtocolDisplayMode
    {
        InlineAndPanel = 0,
        InlineOnly = 1,
        PanelOnly = 2
    }

    [DataContract]
    public sealed class ProtocolFieldConfig
    {
        [DataMember]
        public string Name { get; set; }

        [DataMember]
        public int ByteOffset { get; set; }

        [DataMember]
        public int ByteLength { get; set; }

        [DataMember]
        public string DataType { get; set; }

        [DataMember]
        public string Endian { get; set; }

        [DataMember]
        public string BitRange { get; set; }

        [DataMember]
        public double Scale { get; set; }

        [DataMember]
        public double Offset { get; set; }

        [DataMember]
        public string Unit { get; set; }

        [DataMember]
        public string EnumMap { get; set; }

        public ProtocolFieldConfig()
        {
            Name = string.Empty;
            ByteOffset = 0;
            ByteLength = 1;
            DataType = "uint8";
            Endian = "BE";
            BitRange = string.Empty;
            Scale = 1.0;
            Offset = 0.0;
            Unit = string.Empty;
            EnumMap = string.Empty;
        }

        public ProtocolFieldConfig Clone()
        {
            return new ProtocolFieldConfig
            {
                Name = Name ?? string.Empty,
                ByteOffset = ByteOffset,
                ByteLength = ByteLength,
                DataType = string.IsNullOrWhiteSpace(DataType) ? "uint8" : DataType,
                Endian = string.Equals(Endian, "LE", StringComparison.OrdinalIgnoreCase) ? "LE" : "BE",
                BitRange = BitRange ?? string.Empty,
                Scale = (double.IsNaN(Scale) || double.IsInfinity(Scale)) ? 1.0 : Scale,
                Offset = (double.IsNaN(Offset) || double.IsInfinity(Offset)) ? 0.0 : Offset,
                Unit = Unit ?? string.Empty,
                EnumMap = EnumMap ?? string.Empty
            };
        }
    }

    [DataContract]
    public sealed class ProtocolRuleConfig
    {
        [DataMember]
        public string Name { get; set; }

        [DataMember]
        public bool Enabled { get; set; }

        [DataMember]
        public string Direction { get; set; }

        [DataMember]
        public string MatchPattern { get; set; }

        [DataMember]
        public int FixedLength { get; set; }

        [DataMember]
        public int LengthByteOffset { get; set; }

        [DataMember]
        public int LengthExtraBytes { get; set; }

        [DataMember]
        public string TailHex { get; set; }

        [DataMember]
        public int ChecksumModeIndex { get; set; }

        [DataMember]
        public int ChecksumStartOffset { get; set; }

        [DataMember]
        public List<ProtocolFieldConfig> Fields { get; set; }

        public ProtocolRuleConfig()
        {
            Name = string.Empty;
            Enabled = true;
            Direction = "ALL";
            MatchPattern = string.Empty;
            FixedLength = 0;
            LengthByteOffset = -1;
            LengthExtraBytes = 0;
            TailHex = string.Empty;
            ChecksumModeIndex = 0;
            ChecksumStartOffset = 0;
            Fields = new List<ProtocolFieldConfig>();
        }

        public ProtocolRuleConfig Clone()
        {
            var clone = new ProtocolRuleConfig
            {
                Name = Name ?? string.Empty,
                Enabled = Enabled,
                Direction = NormalizeDirection(Direction),
                MatchPattern = MatchPattern ?? string.Empty,
                FixedLength = FixedLength,
                LengthByteOffset = LengthByteOffset,
                LengthExtraBytes = LengthExtraBytes,
                TailHex = TailHex ?? string.Empty,
                ChecksumModeIndex = (ChecksumModeIndex >= 0 && ChecksumModeIndex <= 7) ? ChecksumModeIndex : 0,
                ChecksumStartOffset = ChecksumStartOffset < 0 ? 0 : ChecksumStartOffset,
                Fields = new List<ProtocolFieldConfig>()
            };

            if (Fields != null)
            {
                for (var i = 0; i < Fields.Count; i++)
                {
                    if (Fields[i] != null)
                        clone.Fields.Add(Fields[i].Clone());
                }
            }

            return clone;
        }

        public static string NormalizeDirection(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return "ALL";
            var v = value.Trim().ToUpperInvariant();
            if (v == "RX" || v == "接收")
                return "RX";
            if (v == "TX" || v == "发送")
                return "TX";
            return "ALL";
        }

        public static ProtocolRuleConfig CreateSampleRule()
        {
            return new ProtocolRuleConfig
            {
                Name = "状态上报",
                Enabled = true,
                Direction = "ALL",
                MatchPattern = "AA 55 ?? 03",
                FixedLength = 9,
                LengthByteOffset = -1,
                LengthExtraBytes = 0,
                TailHex = string.Empty,
                ChecksumModeIndex = 1,
                ChecksumStartOffset = 0,
                Fields = new List<ProtocolFieldConfig>
                {
                    new ProtocolFieldConfig
                    {
                        Name = "地址",
                        ByteOffset = 2,
                        ByteLength = 1,
                        DataType = "uint8",
                        Endian = "BE",
                        Scale = 1.0,
                        Offset = 0.0,
                        Unit = string.Empty,
                        EnumMap = string.Empty
                    },
                    new ProtocolFieldConfig
                    {
                        Name = "温度",
                        ByteOffset = 4,
                        ByteLength = 2,
                        DataType = "int16",
                        Endian = "BE",
                        Scale = 0.1,
                        Offset = 0.0,
                        Unit = "℃",
                        EnumMap = string.Empty
                    },
                    new ProtocolFieldConfig
                    {
                        Name = "状态",
                        ByteOffset = 6,
                        ByteLength = 1,
                        DataType = "uint8",
                        Endian = "BE",
                        Scale = 1.0,
                        Offset = 0.0,
                        Unit = string.Empty,
                        EnumMap = "0=待机;1=运行;2=故障"
                    }
                }
            };
        }

        public static ProtocolRuleConfig CreateSampleDynamicRule()
        {
            return new ProtocolRuleConfig
            {
                Name = "传感器数据",
                Enabled = true,
                Direction = "RX",
                MatchPattern = "5A A5",
                FixedLength = 0,
                LengthByteOffset = 2,
                LengthExtraBytes = 4,
                TailHex = string.Empty,
                ChecksumModeIndex = 4,
                ChecksumStartOffset = 2,
                Fields = new List<ProtocolFieldConfig>
                {
                    new ProtocolFieldConfig
                    {
                        Name = "电压",
                        ByteOffset = 3,
                        ByteLength = 2,
                        DataType = "uint16",
                        Endian = "LE",
                        Scale = 0.01,
                        Offset = 0.0,
                        Unit = "V",
                        EnumMap = string.Empty
                    },
                    new ProtocolFieldConfig
                    {
                        Name = "告警",
                        ByteOffset = 5,
                        ByteLength = 1,
                        DataType = "bit",
                        Endian = "BE",
                        BitRange = string.Empty,
                        Scale = 1.0,
                        Offset = 0.0,
                        Unit = string.Empty,
                        EnumMap = "0=过压;1=过温;2=通信异常"
                    }
                }
            };
        }
    }
}
