using System;
using System.Collections.Generic;
using SComAssistant.Utils;

namespace SComAssistant.Utils
{
    public enum ChecksumMode
    {
        None = 0,
        Crc16ModbusLoHi = 1,
        Crc16ModbusHiLo = 2,
        Crc16CcittFalse = 3,
        Xor8 = 4,
        Sum8 = 5,
        Lrc = 6,
        Crc32 = 7
    }

    public sealed class ChecksumResult
    {
        public ChecksumMode Mode { get; set; }
        public string Name { get; set; }
        public byte[] Bytes { get; set; }
        public string HexDisplay { get; set; }
        public string Detail { get; set; }
    }

    public static class ChecksumCalculator
    {
        private static readonly uint[] Crc32Table = BuildCrc32Table();

        private static uint[] BuildCrc32Table()
        {
            var table = new uint[256];
            for (uint i = 0; i < 256; i++)
            {
                var c = i;
                for (var bit = 0; bit < 8; bit++)
                {
                    if ((c & 1u) != 0)
                        c = 0xEDB88320u ^ (c >> 1);
                    else
                        c >>= 1;
                }
                table[i] = c;
            }
            return table;
        }

        public static ushort ComputeCrc16Modbus(byte[] data)
        {
            ushort crc = 0xFFFF;
            if (data == null)
                return crc;

            for (var i = 0; i < data.Length; i++)
            {
                crc ^= data[i];
                for (var bit = 0; bit < 8; bit++)
                {
                    if ((crc & 0x0001) != 0)
                        crc = (ushort)((crc >> 1) ^ 0xA001);
                    else
                        crc >>= 1;
                }
            }
            return crc;
        }

        public static ushort ComputeCrc16CcittFalse(byte[] data)
        {
            ushort crc = 0xFFFF;
            if (data == null)
                return crc;

            for (var i = 0; i < data.Length; i++)
            {
                crc ^= (ushort)(data[i] << 8);
                for (var bit = 0; bit < 8; bit++)
                {
                    if ((crc & 0x8000) != 0)
                        crc = (ushort)((crc << 1) ^ 0x1021);
                    else
                        crc <<= 1;
                }
            }
            return crc;
        }

        public static uint ComputeCrc32(byte[] data)
        {
            var crc = 0xFFFFFFFFu;
            if (data == null)
                return crc ^ 0xFFFFFFFFu;

            for (var i = 0; i < data.Length; i++)
            {
                var index = (crc ^ data[i]) & 0xFFu;
                crc = Crc32Table[index] ^ (crc >> 8);
            }
            return crc ^ 0xFFFFFFFFu;
        }

        public static byte ComputeXor8(byte[] data)
        {
            byte result = 0;
            if (data == null)
                return result;

            for (var i = 0; i < data.Length; i++)
                result ^= data[i];
            return result;
        }

        public static byte ComputeSum8(byte[] data)
        {
            var sum = 0;
            if (data == null)
                return 0;

            for (var i = 0; i < data.Length; i++)
                sum += data[i];
            return (byte)(sum & 0xFF);
        }

        public static byte ComputeLrc(byte[] data)
        {
            var sum = 0;
            if (data == null)
                return 0;

            for (var i = 0; i < data.Length; i++)
                sum += data[i];
            return (byte)((-sum) & 0xFF);
        }

        public static byte[] ComputeBytes(byte[] data, ChecksumMode mode)
        {
            if (data == null || data.Length == 0 || mode == ChecksumMode.None)
                return new byte[0];

            switch (mode)
            {
                case ChecksumMode.Crc16ModbusLoHi:
                    var modLo = ComputeCrc16Modbus(data);
                    return new byte[] { (byte)(modLo & 0xFF), (byte)((modLo >> 8) & 0xFF) };

                case ChecksumMode.Crc16ModbusHiLo:
                    var modHi = ComputeCrc16Modbus(data);
                    return new byte[] { (byte)((modHi >> 8) & 0xFF), (byte)(modHi & 0xFF) };

                case ChecksumMode.Crc16CcittFalse:
                    var ccitt = ComputeCrc16CcittFalse(data);
                    return new byte[] { (byte)((ccitt >> 8) & 0xFF), (byte)(ccitt & 0xFF) };

                case ChecksumMode.Xor8:
                    return new byte[] { ComputeXor8(data) };

                case ChecksumMode.Sum8:
                    return new byte[] { ComputeSum8(data) };

                case ChecksumMode.Lrc:
                    return new byte[] { ComputeLrc(data) };

                case ChecksumMode.Crc32:
                    var crc32 = ComputeCrc32(data);
                    return new byte[]
                    {
                        (byte)((crc32 >> 24) & 0xFF),
                        (byte)((crc32 >> 16) & 0xFF),
                        (byte)((crc32 >> 8) & 0xFF),
                        (byte)(crc32 & 0xFF)
                    };

                default:
                    return new byte[0];
            }
        }

        public static byte[] AppendChecksum(byte[] data, ChecksumMode mode)
        {
            if (data == null || data.Length == 0 || mode == ChecksumMode.None)
                return data ?? new byte[0];

            var suffix = ComputeBytes(data, mode);
            if (suffix.Length == 0)
                return data;

            var combined = new byte[data.Length + suffix.Length];
            Buffer.BlockCopy(data, 0, combined, 0, data.Length);
            Buffer.BlockCopy(suffix, 0, combined, data.Length, suffix.Length);
            return combined;
        }

        public static List<ChecksumResult> ComputeAll(byte[] data)
        {
            var results = new List<ChecksumResult>(7);
            if (data == null || data.Length == 0)
                return results;

            var modes = new ChecksumMode[]
            {
                ChecksumMode.Crc16ModbusLoHi,
                ChecksumMode.Crc16ModbusHiLo,
                ChecksumMode.Crc16CcittFalse,
                ChecksumMode.Xor8,
                ChecksumMode.Sum8,
                ChecksumMode.Lrc,
                ChecksumMode.Crc32
            };

            var names = new string[]
            {
                "CRC16-Modbus(低前)",
                "CRC16-Modbus(高前)",
                "CRC16-CCITT",
                "XOR (异或)",
                "SUM8 (累加和)",
                "LRC (补码)",
                "CRC32 (IEEE)"
            };

            for (var i = 0; i < modes.Length; i++)
            {
                var bytes = ComputeBytes(data, modes[i]);
                results.Add(new ChecksumResult
                {
                    Mode = modes[i],
                    Name = names[i],
                    Bytes = bytes,
                    HexDisplay = HexCodec.Format(bytes),
                    Detail = "0x" + BitConverter.ToString(bytes).Replace("-", string.Empty)
                });
            }

            return results;
        }
    }
}
