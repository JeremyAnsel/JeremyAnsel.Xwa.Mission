using System.Text;

namespace JeremyAnsel.Xwa.Mission;

internal static class BinaryWriterExtensions
{
    public static void WriteFixedLengthString(this BinaryWriter file, string text, int length)
    {
        var bytes = new byte[length];

        bytes.WriteFixedLengthString(0, text, length);

        file.Write(bytes);
    }

    public static void WriteFixedLengthStringOrNull(this BinaryWriter file, string text, int length)
    {
        if (string.IsNullOrEmpty(text))
        {
            file.Write((byte)0);
            return;
        }

        file.WriteFixedLengthString(text, length);
    }

    public static void WriteVariableLengthString(this BinaryWriter file, string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            file.Write((short)0);
            return;
        }

        var bytes = Encoding.ASCII.GetBytes(text);

        file.Write((short)bytes.Length);
        file.Write(bytes);
    }
}
