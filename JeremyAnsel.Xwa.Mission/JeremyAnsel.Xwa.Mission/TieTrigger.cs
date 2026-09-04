namespace JeremyAnsel.Xwa.Mission;

public class TieTrigger
{
    public const int Length = 0x06;

    public TieTrigger()
    {
    }

    public TieCondition Condition { get; set; }

    public TieClass VariableType { get; set; }

    public byte Variable { get; set; }

    public TieAmount Amount { get; set; }

    public short Parameter { get; set; }

    public static TieTrigger FromByteArray(byte[] array)
    {
        if (array == null)
        {
            throw new ArgumentNullException("array");
        }

        if (array.Length != TieTrigger.Length)
        {
            throw new ArgumentOutOfRangeException("array");
        }

        var trigger = new TieTrigger();

        trigger.Condition = (TieCondition)array[0x00];
        trigger.VariableType = (TieClass)array[0x01];
        trigger.Variable = array[0x02];
        trigger.Amount = (TieAmount)array[0x03];
        trigger.Parameter = BitConverter.ToInt16(array, 0x04);

        return trigger;
    }

    public byte[] ToByteArray()
    {
        var array = new byte[TieTrigger.Length];

        array[0x00] = (byte)this.Condition;
        array[0x01] = (byte)this.VariableType;
        array[0x02] = this.Variable;
        array[0x03] = (byte)this.Amount;
        BitConverter.GetBytes(this.Parameter).CopyTo(array, 0x04);

        return array;
    }

    public override string ToString()
    {
        return string.Concat(this.Amount, " of ", this.VariableType, " ", this.Variable, " ", this.Condition, " ", this.Parameter);
    }
}
