namespace JeremyAnsel.Xwa.Mission;

public class TieBriefingCraft
{
    public const int Length = 0x18;

    public TieBriefingCraft()
    {
        this.Unk08 = new byte[16];
    }

    public byte CraftId { get; set; }

    public byte Iff { get; set; }

    public short PositionX { get; set; }

    public short PositionY { get; set; }

    public short Rotation { get; set; }

    public byte[] Unk08 { get; private set; }

    public static TieBriefingCraft FromByteArray(byte[] array)
    {
        if (array == null)
        {
            throw new ArgumentNullException("array");
        }

        if (array.Length != TieBriefingCraft.Length)
        {
            throw new ArgumentOutOfRangeException("array");
        }

        var craft = new TieBriefingCraft();

        craft.CraftId = array[0x00];
        craft.Iff = array[0x01];
        craft.PositionX = BitConverter.ToInt16(array, 0x02);
        craft.PositionY = BitConverter.ToInt16(array, 0x04);
        craft.Rotation = BitConverter.ToInt16(array, 0x06);
        array.ReadUnknown(0x08, craft.Unk08);

        return craft;
    }

    public byte[] ToByteArray()
    {
        var array = new byte[TieBriefingCraft.Length];

        array[0x00] = this.CraftId;
        array[0x01] = this.Iff;
        BitConverter.GetBytes(this.PositionX).CopyTo(array, 0x02);
        BitConverter.GetBytes(this.PositionY).CopyTo(array, 0x04);
        BitConverter.GetBytes(this.Rotation).CopyTo(array, 0x06);
        array.WriteUnknown(0x08, this.Unk08);

        return array;
    }
}
