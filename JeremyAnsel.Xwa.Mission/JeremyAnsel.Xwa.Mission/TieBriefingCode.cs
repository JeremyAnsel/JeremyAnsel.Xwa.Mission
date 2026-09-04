namespace JeremyAnsel.Xwa.Mission;

public class TieBriefingCode
{
    public const int LengthType1 = 0x320A;

    public const int LengthType2 = 0xC8A;

    public TieBriefingCode()
    {
        this.Code = new short[6400];
    }

    public short RunningLength { get; set; }

    public short CurrentTime { get; set; }

    public short StartLength { get; set; }

    public short CodeLength { get; set; }

    public short TitleUnused { get; set; }

    public short[] Code { get; private set; }

    public static TieBriefingCode FromByteArray(byte[] array)
    {
        if (array == null)
        {
            throw new ArgumentNullException("array");
        }

        if (array.Length != TieBriefingCode.LengthType1 && array.Length != TieBriefingCode.LengthType2)
        {
            throw new ArgumentOutOfRangeException("array");
        }

        var code = new TieBriefingCode();

        code.RunningLength = BitConverter.ToInt16(array, 0x00);
        code.CurrentTime = BitConverter.ToInt16(array, 0x02);
        code.StartLength = BitConverter.ToInt16(array, 0x04);
        code.CodeLength = BitConverter.ToInt16(array, 0x06);
        code.TitleUnused = BitConverter.ToInt16(array, 0x08);

        if (array.Length == LengthType1)
        {
            for (int i = 0; i < 6400; i++)
            {
                code.Code[i] = BitConverter.ToInt16(array, 0x0A + i * 2);
            }
        }
        else
        {
            for (int i = 0; i < 1600; i++)
            {
                code.Code[i] = BitConverter.ToInt16(array, 0x0A + i * 2);
            }
        }

        return code;
    }

    public byte[] ToByteArray(int type)
    {
        if (type != 0 && type != 1)
        {
            throw new ArgumentOutOfRangeException(nameof(type));
        }

        byte[] array;

        if (type == 0)
        {
            array = new byte[LengthType1];
        }
        else
        {
            array = new byte[LengthType2];
        }

        BitConverter.GetBytes(this.RunningLength).CopyTo(array, 0x00);
        BitConverter.GetBytes(this.CurrentTime).CopyTo(array, 0x02);
        BitConverter.GetBytes(this.StartLength).CopyTo(array, 0x04);
        BitConverter.GetBytes(this.CodeLength).CopyTo(array, 0x06);
        BitConverter.GetBytes(this.TitleUnused).CopyTo(array, 0x08);

        if (type == 0)
        {
            for (int i = 0; i < 6400; i++)
            {
                BitConverter.GetBytes(this.Code[i]).CopyTo(array, 0x0A + i * 2);
            }
        }
        else
        {
            for (int i = 0; i < 1600; i++)
            {
                BitConverter.GetBytes(this.Code[i]).CopyTo(array, 0x0A + i * 2);
            }
        }

        return array;
    }
}
