namespace JeremyAnsel.Xwa.Mission;

public class TieRadioMessage
{
    public const int Length = 0xA0;

    public TieRadioMessage()
    {
        this.ForTeams = new byte[10];
        this.Condition = new TieTriggerPair[2];
        for (int i = 0; i < this.Condition.Length; i++)
        {
            this.Condition[i] = new TieTriggerPair();
        }

        this.Unk7A = new byte[8];
        this.Unk8D = new byte[1];
        this.Unk9A = new byte[2];
        this.Unk9D = new byte[3];
    }

    public string Text { get; set; } = string.Empty;

    public byte[] ForTeams { get; private set; }

    public TieTriggerPair[] Condition { get; private set; }

    public byte[] Unk7A { get; private set; }

    public int FG { get; set; }

    public int MessageType { get; set; }

    public byte TimePassed { get; set; }

    public byte Op { get; set; }

    public byte Side { get; set; }

    public byte[] Unk8D { get; private set; }

    public TieTrigger Trigger1 { get; set; } = new();

    public TieTrigger Trigger2 { get; set; } = new();

    public byte[] Unk9A { get; private set; }

    public byte TriggersOperator { get; set; }

    public byte[] Unk9D { get; private set; }

    public static TieRadioMessage FromByteArray(byte[] array)
    {
        if (array == null)
        {
            throw new ArgumentNullException("array");
        }

        if (array.Length != TieRadioMessage.Length)
        {
            throw new ArgumentOutOfRangeException("array");
        }

        var message = new TieRadioMessage();

        message.Text = array.ReadFixedLengthString(0x00, 80);

        for (int i = 0; i < message.ForTeams.Length; i++)
        {
            message.ForTeams[i] = array[0x50 + i];
        }

        for (int i = 0; i < message.Condition.Length; i++)
        {
            message.Condition[i] = TieTriggerPair.FromByteArray(array.Subarray(0x5A, i, TieTriggerPair.Length));
        }

        array.ReadUnknown(0x7A, message.Unk7A);
        message.FG = BitConverter.ToInt32(array, 0x82);
        message.MessageType = BitConverter.ToInt32(array, 0x86);
        message.TimePassed = array[0x8A];
        message.Op = array[0x8B];
        message.Side = array[0x8C];
        array.ReadUnknown(0x8D, message.Unk8D);
        message.Trigger1 = TieTrigger.FromByteArray(array.Subarray(0x8E, TieTrigger.Length));
        message.Trigger2 = TieTrigger.FromByteArray(array.Subarray(0x94, TieTrigger.Length));
        array.ReadUnknown(0x9A, message.Unk9A);
        message.TriggersOperator = array[0x9C];
        array.ReadUnknown(0x9D, message.Unk9D);

        return message;
    }

    public byte[] ToByteArray()
    {
        var array = new byte[TieRadioMessage.Length];

        array.WriteFixedLengthString(0x00, this.Text, 80);

        for (int i = 0; i < this.ForTeams.Length; i++)
        {
            array[0x50 + i] = this.ForTeams[i];
        }

        for (int i = 0; i < this.Condition.Length; i++)
        {
            (this.Condition[i] ?? new TieTriggerPair()).ToByteArray().CopyTo(array, 0x5A + i * TieTriggerPair.Length);
        }

        array.WriteUnknown(0x7A, this.Unk7A);
        BitConverter.GetBytes(this.FG).CopyTo(array, 0x82);
        BitConverter.GetBytes(this.MessageType).CopyTo(array, 0x86);
        array[0x8A] = this.TimePassed;
        array[0x8B] = this.Op;
        array[0x8C] = this.Side;
        array.WriteUnknown(0x8D, this.Unk8D);
        (this.Trigger1 ?? new TieTrigger()).ToByteArray().CopyTo(array, 0x8E);
        (this.Trigger2 ?? new TieTrigger()).ToByteArray().CopyTo(array, 0x94);
        array.WriteUnknown(0x9A, this.Unk9A);
        array[0x9C] = this.TriggersOperator;
        array.WriteUnknown(0x9D, this.Unk9D);

        return array;
    }

    public override string ToString()
    {
        return this.Text;
    }
}
