namespace JeremyAnsel.Xwa.Mission;

public class TieGoal
{
    public const int Length = 0x50;

    public TieGoal()
    {
        this.AppliesToTeam = new byte[10];
        this.Unk10 = new byte[64];
    }

    public TieGoalType GoalType { get; set; }

    public TieCondition Condition { get; set; }

    public TieAmount Amount { get; set; }

    public byte Points { get; set; }

    public byte[] AppliesToTeam { get; private set; }

    public byte Time { get; set; }

    public byte SequenceNumber { get; set; }

    public byte[] Unk10 { get; private set; }

    public static TieGoal FromByteArray(byte[] array)
    {
        if (array == null)
        {
            throw new ArgumentNullException("array");
        }

        if (array.Length != Length)
        {
            throw new ArgumentOutOfRangeException("array");
        }

        var goal = new TieGoal();

        goal.GoalType = (TieGoalType)array[0x00];
        goal.Condition = (TieCondition)array[0x01];
        goal.Amount = (TieAmount)array[0x02];
        goal.Points = array[0x03];

        for (int i = 0; i < goal.AppliesToTeam.Length; i++)
        {
            goal.AppliesToTeam[i] = array[0x04 + i];
        }

        goal.Time = array[0x0E];
        goal.SequenceNumber = array[0x0F];
        array.ReadUnknown(0x10, goal.Unk10);

        return goal;
    }

    public byte[] ToByteArray()
    {
        var array = new byte[Length];

        array[0x00] = (byte)this.GoalType;
        array[0x01] = (byte)this.Condition;
        array[0x02] = (byte)this.Amount;
        array[0x03] = this.Points;

        for (int i = 0; i < this.AppliesToTeam.Length; i++)
        {
            array[0x04 + i] = this.AppliesToTeam[i];
        }

        array[0x0E] = this.Time;
        array[0x0F] = this.SequenceNumber;
        array.WriteUnknown(0x10, this.Unk10);

        return array;
    }
}
