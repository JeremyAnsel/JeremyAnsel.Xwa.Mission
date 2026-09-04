namespace JeremyAnsel.Xwa.Mission;

public class TieTriggerPair
{
    public const int Length = 0x10;

    public TieTriggerPair()
    {
        this.Triggers = new TieTrigger[2];
        for (int i = 0; i < this.Triggers.Length; i++)
        {
            this.Triggers[i] = new TieTrigger();
        }

        this.TriggerUsed = new byte[2];
        this.Unk0F = new byte[1];
    }

    public TieTrigger[] Triggers { get; private set; }

    public byte[] TriggerUsed { get; set; }

    public TieOperator Operator { get; set; }

    public byte[] Unk0F { get; private set; }

    public static TieTriggerPair FromByteArray(byte[] array)
    {
        if (array == null)
        {
            throw new ArgumentNullException("array");
        }

        if (array.Length != TieTriggerPair.Length)
        {
            throw new ArgumentOutOfRangeException("array");
        }

        var pair = new TieTriggerPair();

        for (int i = 0; i < pair.Triggers.Length; i++)
        {
            pair.Triggers[i] = TieTrigger.FromByteArray(array.Subarray(0x00 + i * TieTrigger.Length, TieTrigger.Length));
        }

        pair.TriggerUsed = array.Subarray(0x0C, 2);
        pair.Operator = (TieOperator)array[0x0E];
        Array.Copy(array, 0x0F, pair.Unk0F, 0, pair.Unk0F.Length);

        return pair;
    }

    public byte[] ToByteArray()
    {
        var array = new byte[TieTriggerPair.Length];

        for (int i = 0; i < this.Triggers.Length; i++)
        {
            (this.Triggers[i] ?? new TieTrigger()).ToByteArray().CopyTo(array, 0x00 + i * TieTrigger.Length);
        }

        this.TriggerUsed.CopyTo(array, 0x0C);
        array[0x0E] = (byte)this.Operator;
        this.Unk0F.CopyTo(array, 0x0F);

        return array;
    }
}
