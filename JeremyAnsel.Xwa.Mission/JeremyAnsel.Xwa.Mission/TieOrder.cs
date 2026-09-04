namespace JeremyAnsel.Xwa.Mission;

public class TieOrder
{
    public const int Length = 0x94;

    public TieOrder()
    {
        this.Waypoints = new TieWaypoint[8];
        for (int i = 0; i < this.Waypoints.Length; i++)
        {
            this.Waypoints[i] = new TieWaypoint();
        }

        this.Unk54 = new byte[64];
    }

    public TieOrderId OrderId { get; set; }

    public byte Throttle { get; set; }

    public byte Var0 { get; set; }

    public byte Var1 { get; set; }

    public short Var2 { get; set; }

    public TieOrderSecondaryTarget SecondaryTarget { get; set; } = new();

    public TieOrderPrimaryTarget PrimaryTarget { get; set; } = new();

    public short SpeedMph { get; set; }

    public TieWaypoint[] Waypoints { get; private set; }

    public byte[] Unk54 { get; private set; }

    public static TieOrder FromByteArray(byte[] array)
    {
        if (array == null)
        {
            throw new ArgumentNullException("array");
        }

        if (array.Length != TieOrder.Length)
        {
            throw new ArgumentOutOfRangeException("array");
        }

        var order = new TieOrder();

        order.OrderId = (TieOrderId)array[0x00];
        order.Throttle = array[0x01];
        order.Var0 = array[0x02];
        order.Var1 = array[0x03];
        order.Var2 = BitConverter.ToInt16(array, 0x04);
        order.SecondaryTarget = TieOrderSecondaryTarget.FromByteArray(array.Subarray(0x06, TieOrderSecondaryTarget.Length));
        order.PrimaryTarget = TieOrderPrimaryTarget.FromByteArray(array.Subarray(0x0C, TieOrderPrimaryTarget.Length));
        order.SpeedMph = BitConverter.ToInt16(array, 0x12);

        for (int i = 0; i < order.Waypoints.Length; i++)
        {
            order.Waypoints[i] = TieWaypoint.FromByteArray(array.Subarray(0x14, i, TieWaypoint.Length));
        }

        array.ReadUnknown(0x54, order.Unk54);

        return order;
    }

    public byte[] ToByteArray()
    {
        var array = new byte[TieOrder.Length];

        array[0x00] = (byte)this.OrderId;
        array[0x01] = this.Throttle;
        array[0x02] = this.Var0;
        array[0x03] = this.Var1;
        BitConverter.GetBytes(this.Var2).CopyTo(array, 0x04);
        (this.SecondaryTarget ?? new TieOrderSecondaryTarget()).ToByteArray().CopyTo(array, 0x06);
        (this.PrimaryTarget ?? new TieOrderPrimaryTarget()).ToByteArray().CopyTo(array, 0x0C);
        BitConverter.GetBytes(this.SpeedMph).CopyTo(array, 0x12);

        for (int i = 0; i < this.Waypoints.Length; i++)
        {
            (this.Waypoints[i] ?? new TieWaypoint()).ToByteArray().CopyTo(array, 0x14 + i * TieWaypoint.Length);
        }

        array.WriteUnknown(0x54, this.Unk54);

        return array;
    }
}
