namespace JeremyAnsel.Xwa.Mission;

public class TieSquadron
{
    public const int Length = 0x57;

    public TieSquadron()
    {
        this.Unk40 = new byte[2];
        this.Unk56 = new byte[1];
    }

    public string Name { get; set; } = string.Empty;

    public byte[] Unk40 { get; private set; }

    public string SpecialCargoName { get; set; } = string.Empty;

    public byte[] Unk56 { get; private set; }

    public static TieSquadron FromByteArray(byte[] array)
    {
        if (array == null)
        {
            throw new ArgumentNullException("array");
        }

        if (array.Length != TieSquadron.Length)
        {
            throw new ArgumentOutOfRangeException("array");
        }

        var obj = new TieSquadron();

        obj.Name = array.ReadFixedLengthString(0x00, 64);
        array.ReadUnknown(0x40, obj.Unk40);
        obj.SpecialCargoName = array.ReadFixedLengthString(0x42, 20);
        array.ReadUnknown(0x56, obj.Unk56);

        return obj;
    }

    public byte[] ToByteArray()
    {
        var array = new byte[TieSquadron.Length];

        array.WriteFixedLengthString(0x00, this.Name, 64);
        array.WriteUnknown(0x40, this.Unk40);
        array.WriteFixedLengthString(0x42, this.SpecialCargoName, 20);
        array.WriteUnknown(0x56, this.Unk56);

        return array;
    }

    public override string ToString()
    {
        return string.Concat(this.Name, "|", this.SpecialCargoName);
    }
}
