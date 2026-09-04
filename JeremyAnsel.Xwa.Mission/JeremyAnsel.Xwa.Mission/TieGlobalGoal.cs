namespace JeremyAnsel.Xwa.Mission;

public class TieGlobalGoal
{
    public const int Length = 0x7A;

    public TieGlobalGoal()
    {
        this.Triggers = new TieTriggerPair[2];
        for (int i = 0; i < this.Triggers.Length; i++)
        {
            this.Triggers[i] = new TieTriggerPair();
        }

        this.Unk34 = new byte[4];
        this.Unk39 = new byte[65];
    }

    public TieTriggerPair[] Triggers { get; private set; }

    public string Name { get; set; } = string.Empty;

    public byte Version { get; set; }

    public byte Op { get; set; }

    public byte TimePassed { get; set; }

    public byte Points { get; set; }

    public byte[] Unk34 { get; private set; }

    public byte SequenceNumber { get; set; }

    public byte[] Unk39 { get; private set; }

    public static TieGlobalGoal FromByteArray(byte[] array)
    {
        if (array == null)
        {
            throw new ArgumentNullException("array");
        }

        if (array.Length != Length)
        {
            throw new ArgumentOutOfRangeException("array");
        }

        var goal = new TieGlobalGoal();

        for (int i = 0; i < goal.Triggers.Length; i++)
        {
            goal.Triggers[i] = TieTriggerPair.FromByteArray(array.Subarray(0x00, i, TieTriggerPair.Length));
        }

        goal.Name = array.ReadFixedLengthString(0x20, 16);

        goal.Version = array[0x30];
        goal.Op = array[0x31];
        goal.TimePassed = array[0x32];
        goal.Points = array[0x33];
        array.ReadUnknown(0x34, goal.Unk34);
        goal.SequenceNumber = array[0x38];
        array.ReadUnknown(0x39, goal.Unk39);

        return goal;
    }

    public byte[] ToByteArray()
    {
        var array = new byte[Length];

        for (int i = 0; i < this.Triggers.Length; i++)
        {
            (this.Triggers[i] ?? new TieTriggerPair()).ToByteArray().CopyTo(array, 0x00 + i * TieTriggerPair.Length);
        }

        array.WriteFixedLengthString(0x20, this.Name, 16);

        array[0x30] = this.Version;
        array[0x31] = this.Op;
        array[0x32] = this.TimePassed;
        array[0x33] = this.Points;
        array.WriteUnknown(0x34, this.Unk34);
        array[0x38] = this.SequenceNumber;
        array.WriteUnknown(0x39, this.Unk39);

        return array;
    }
}
