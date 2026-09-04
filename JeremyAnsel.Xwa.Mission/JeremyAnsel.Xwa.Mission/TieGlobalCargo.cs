namespace JeremyAnsel.Xwa.Mission;

public class TieGlobalCargo
{
    public const int Length = 0x8C;

    public TieGlobalCargo()
    {
        this.Unk4C = new byte[64];
    }

    public string Cargo { get; set; } = string.Empty;

    public int Id { get; set; }

    public int Count { get; set; }

    public byte CargoType { get; set; }

    public byte Volume { get; set; }

    public byte Value { get; set; }

    public byte Volatility { get; set; }

    public byte[] Unk4C { get; private set; }

    public static TieGlobalCargo FromByteArray(byte[] array)
    {
        if (array == null)
        {
            throw new ArgumentNullException("array");
        }

        if (array.Length != Length)
        {
            throw new ArgumentOutOfRangeException("array");
        }

        var cargo = new TieGlobalCargo();

        cargo.Cargo = array.ReadFixedLengthString(0x00, 64);
        cargo.Id = BitConverter.ToInt32(array, 0x40);
        cargo.Count = BitConverter.ToInt32(array, 0x44);
        cargo.CargoType = array[0x48];
        cargo.Volume = array[0x49];
        cargo.Value = array[0x4A];
        cargo.Volatility = array[0x4B];
        array.ReadUnknown(0x4C, cargo.Unk4C);

        return cargo;
    }

    public byte[] ToByteArray()
    {
        var array = new byte[Length];

        array.WriteFixedLengthString(0x00, this.Cargo, 64);
        BitConverter.GetBytes(this.Id).CopyTo(array, 0x40);
        BitConverter.GetBytes(this.Count).CopyTo(array, 0x44);
        array[0x48] = this.CargoType;
        array[0x49] = this.Volume;
        array[0x4A] = this.Value;
        array[0x4B] = this.Volatility;
        array.WriteUnknown(0x4C, this.Unk4C);

        return array;
    }

    public override string ToString()
    {
        return this.Cargo;
    }
}
