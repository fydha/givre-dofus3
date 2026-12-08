// Remplacement open source de GivreCore.Protobuf (absent du depot publie).
// Decodeur/encodeur protobuf generique. Aucune partie MITM ni injection.
using System.Text;

namespace GivreCore.Protobuf
{
    public enum WireType { Varint = 0, I64 = 1, Fixed64 = 1, Len = 2, LengthDelimited = 2, I32 = 5, Fixed32 = 5 }

    public sealed class ProtoField
    {
        public int Field { get; set; }
        public WireType Wire { get; set; }
        public ulong Varint { get; set; }
        public string? String { get; set; }
        public byte[]? Bytes { get; set; }
        public List<ProtoField>? Message { get; set; }

        // Lectures typees (varint, zigzag, fixed32/fixed64 little-endian).
        public long AsSignedVarint => unchecked((long)Varint);
        public long ZigZag => (long)(Varint >> 1) ^ -(long)(Varint & 1);
        public uint AsU32 => Bytes is { Length: >= 4 } b ? BitConverter.ToUInt32(b, 0) : 0u;
        public int AsI32 => unchecked((int)AsU32);
        public ulong AsU64 => Bytes is { Length: >= 8 } b ? BitConverter.ToUInt64(b, 0) : 0UL;
        public long AsI64 => unchecked((long)AsU64);
        public float AsFloat => BitConverter.Int32BitsToSingle(AsI32);
        public double AsDouble => BitConverter.Int64BitsToDouble(AsI64);
    }

    public static class RawProtobuf
    {
        public static byte[] Encode(IEnumerable<ProtoField> fields)
        {
            using var ms = new MemoryStream();
            foreach (var f in fields)
            {
                WriteVarint(ms, ((ulong)f.Field << 3) | (ulong)f.Wire);
                if (f.Wire == WireType.Varint)
                {
                    WriteVarint(ms, f.Varint);
                    continue;
                }
                if (f.Wire is WireType.I32 or WireType.I64)
                {
                    int size = f.Wire == WireType.I32 ? 4 : 8;
                    var raw = new byte[size];
                    if (f.Bytes is not null) Array.Copy(f.Bytes, raw, Math.Min(size, f.Bytes.Length));
                    ms.Write(raw);
                    continue;
                }
                byte[] bytes = f.Message is not null ? Encode(f.Message)
                    : f.String is not null ? Encoding.UTF8.GetBytes(f.String)
                    : f.Bytes ?? Array.Empty<byte>();
                WriteVarint(ms, (ulong)bytes.Length);
                ms.Write(bytes);
            }
            return ms.ToArray();
        }

        public static byte[] EncodeVarint(ulong value)
        {
            using var ms = new MemoryStream();
            WriteVarint(ms, value);
            return ms.ToArray();
        }

        public static bool TryReadVarint(byte[] data, ref int position, out ulong value)
        {
            int start = position;
            try { value = ReadVarint(data, ref position); return true; }
            catch (FormatException) { position = start; value = 0; return false; }
        }

        private static void WriteVarint(Stream s, ulong value)
        {
            while (value >= 0x80)
            {
                s.WriteByte((byte)(value | 0x80));
                value >>= 7;
            }
            s.WriteByte((byte)value);
        }

        public static List<ProtoField> Parse(byte[] bytes) => Parse(bytes.AsSpan(), 0);

        private static List<ProtoField> Parse(ReadOnlySpan<byte> data, int depth)
        {
            if (depth > 20) throw new FormatException("Protobuf nesting too deep.");
            var fields = new List<ProtoField>();
            int position = 0;
            while (position < data.Length)
            {
                ulong key = ReadVarint(data, ref position);
                var wire = (WireType)(key & 7);
                if (key >> 3 is 0 or > 536870911 || wire is not (WireType.Varint or WireType.Len or WireType.I32 or WireType.I64))
                    throw new FormatException("Invalid protobuf field.");
                var field = new ProtoField { Field = checked((int)(key >> 3)), Wire = wire };
                if (wire == WireType.Varint)
                    field.Varint = ReadVarint(data, ref position);
                else if (wire is WireType.I32 or WireType.I64)
                {
                    int size = wire == WireType.I32 ? 4 : 8;
                    if (size > data.Length - position) throw new FormatException("Truncated fixed field.");
                    field.Bytes = data.Slice(position, size).ToArray();
                    position += size;
                }
                else
                {
                    ulong length = ReadVarint(data, ref position);
                    if (length > (ulong)(data.Length - position)) throw new FormatException("Invalid length.");
                    field.Bytes = data.Slice(position, (int)length).ToArray();
                    position += (int)length;
                    try { field.Message = Parse(field.Bytes, depth + 1); }
                    catch (FormatException) { /* leaf is bytes rather than a nested message */ }
                }
                fields.Add(field);
            }
            return fields;
        }

        public static ulong ReadVarint(ReadOnlySpan<byte> data, ref int position)
        {
            ulong value = 0;
            for (int i = 0; i < 10; i++)
            {
                if (position >= data.Length) throw new FormatException("Truncated varint.");
                byte b = data[position++];
                if (i == 9 && b > 1) throw new FormatException("Oversized varint.");
                value |= (ulong)(b & 0x7f) << (i * 7);
                if ((b & 0x80) == 0) return value;
            }
            throw new FormatException("Unterminated varint.");
        }
    }
}
