using System.Globalization;

namespace JeremyAnsel.Xwa.Mission;

public class TieWaypoint
{
    public const int Length = 0x08;

    public TieWaypoint()
    {
    }

    public short PositionX { get; set; }

    public short PositionY { get; set; }

    public short PositionZ { get; set; }

    public short IsUsed { get; set; }

    public static TieWaypoint FromByteArray(byte[] array)
    {
        if (array == null)
        {
            throw new ArgumentNullException("array");
        }

        if (array.Length != TieWaypoint.Length)
        {
            throw new ArgumentOutOfRangeException("array");
        }

        var point = new TieWaypoint();

        point.PositionX = BitConverter.ToInt16(array, 0x00);
        point.PositionY = BitConverter.ToInt16(array, 0x02);
        point.PositionZ = BitConverter.ToInt16(array, 0x04);
        point.IsUsed = BitConverter.ToInt16(array, 0x06);

        return point;
    }

    public byte[] ToByteArray()
    {
        var array = new byte[TieWaypoint.Length];

        BitConverter.GetBytes(this.PositionX).CopyTo(array, 0x00);
        BitConverter.GetBytes(this.PositionY).CopyTo(array, 0x02);
        BitConverter.GetBytes(this.PositionZ).CopyTo(array, 0x04);
        BitConverter.GetBytes(this.IsUsed).CopyTo(array, 0x06);

        return array;
    }

    public override string ToString()
    {
        return string.Format(
            CultureInfo.InvariantCulture,
            "{0};{1};{2};{3}",
            this.PositionX,
            this.PositionY,
            this.PositionZ,
            this.IsUsed);
    }
}
