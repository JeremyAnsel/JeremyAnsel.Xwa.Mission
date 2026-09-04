namespace JeremyAnsel.Xwa.Mission;

public class TieOrderSecondaryTarget
{
    public const int Length = 0x06;

    public TieOrderSecondaryTarget()
    {
    }

    public TieClass ClassA { get; set; }

    public TieClass ClassB { get; set; }

    public byte ParameterA { get; set; }

    public byte ParameterB { get; set; }

    public TieOperator Operator { get; set; }

    public byte M05Unused { get; set; }

    public static TieOrderSecondaryTarget FromByteArray(byte[] array)
    {
        if (array == null)
        {
            throw new ArgumentNullException("array");
        }

        if (array.Length != TieOrderSecondaryTarget.Length)
        {
            throw new ArgumentOutOfRangeException("array");
        }

        var target = new TieOrderSecondaryTarget();

        target.ClassA = (TieClass)array[0x00];
        target.ClassB = (TieClass)array[0x01];
        target.ParameterA = array[0x02];
        target.ParameterB = array[0x03];
        target.Operator = (TieOperator)array[0x04];
        target.M05Unused = array[0x05];

        return target;
    }

    public byte[] ToByteArray()
    {
        var array = new byte[TieOrderSecondaryTarget.Length];

        array[0x00] = (byte)this.ClassA;
        array[0x01] = (byte)this.ClassB;
        array[0x02] = this.ParameterA;
        array[0x03] = this.ParameterB;
        array[0x04] = (byte)this.Operator;
        array[0x05] = this.M05Unused;

        return array;
    }
}
