using System.Text;

namespace JeremyAnsel.Xwa.Mission;

internal static class BinaryReaderExtensions
{
    public static string ReadFixedLengthString(this BinaryReader file, int length)
    {
        string text = Encoding.ASCII.GetString(file.ReadBytes(length));

        int index = text.IndexOf('\0');

        if (index == -1)
        {
            return text;
        }

        return text[..index];
    }

    public static string ReadFixedLengthStringOrNull(this BinaryReader file, int length)
    {
        if (file.ReadByte() == 0)
        {
            return string.Empty;
        }

        file.BaseStream.Position -= 1;

        return file.ReadFixedLengthString(length);
    }

    public static string ReadVariableLengthString(this BinaryReader file)
    {
        short length = file.ReadInt16();

        if (length == 0)
        {
            return string.Empty;
        }

        return Encoding.ASCII.GetString(file.ReadBytes(length));
    }
}
