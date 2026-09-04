namespace JeremyAnsel.Xwa.Mission;

public class TieOrderPrimaryTarget
{
    public const int Length = 0x06;

    public TieOrderPrimaryTarget()
    {
    }

    public TieClass ClassA { get; set; }

    public byte ParameterA { get; set; }

    public TieClass ClassB { get; set; }

    public byte ParameterB { get; set; }

    public TieOperator Operator { get; set; }

    public byte M05Unused { get; set; }

    public static TieOrderPrimaryTarget FromByteArray(byte[] array)
    {
        if (array == null)
        {
            throw new ArgumentNullException("array");
        }

        if (array.Length != TieOrderPrimaryTarget.Length)
        {
            throw new ArgumentOutOfRangeException("array");
        }

        var target = new TieOrderPrimaryTarget();

        target.ClassA = (TieClass)array[0x00];
        target.ParameterA = array[0x01];
        target.ClassB = (TieClass)array[0x02];
        target.ParameterB = array[0x03];
        target.Operator = (TieOperator)array[0x04];
        target.M05Unused = array[0x05];

        return target;
    }

    public byte[] ToByteArray()
    {
        var array = new byte[TieOrderPrimaryTarget.Length];

        array[0x00] = (byte)this.ClassA;
        array[0x01] = this.ParameterA;
        array[0x02] = (byte)this.ClassB;
        array[0x03] = this.ParameterB;
        array[0x04] = (byte)this.Operator;
        array[0x05] = this.M05Unused;

        return array;
    }
}
