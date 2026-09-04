namespace JeremyAnsel.Xwa.Mission;

public class TieRegion
{
    public const int Length = 0x84;

    public TieRegion()
    {
        this.Unk44 = new byte[64];
    }

    public string Name { get; set; } = string.Empty;

    public int Id { get; set; }

    public byte[] Unk44 { get; private set; }

    public static TieRegion FromByteArray(byte[] array)
    {
        if (array == null)
        {
            throw new ArgumentNullException("array");
        }

        if (array.Length != TieRegion.Length)
        {
            throw new ArgumentOutOfRangeException("array");
        }

        var region = new TieRegion();

        region.Name = array.ReadFixedLengthString(0x00, 64);
        region.Id = BitConverter.ToInt32(array, 0x40);
        array.ReadUnknown(0x44, region.Unk44);

        return region;
    }

    public byte[] ToByteArray()
    {
        byte[] array = new byte[TieRegion.Length];

        array.WriteFixedLengthString(0x00, this.Name, 64);
        BitConverter.GetBytes(this.Id).CopyTo(array, 0x40);
        array.WriteUnknown(0x44, this.Unk44);

        return array;
    }

    public override string ToString()
    {
        return this.Name;
    }
}
