namespace JeremyAnsel.Xwa.Mission;

public class TieTeam
{
    public const int Length = 0x1E5;

    public TieTeam()
    {
        this.Unk010 = new byte[8];
        this.TeamAllied = new TieAllegeance[10];
        this.MessageDelay = new byte[3];
        this.Unk1A5 = new byte[64];
    }

    public string Name { get; set; } = string.Empty;

    public byte[] Unk010 { get; private set; }

    public TieAllegeance[] TeamAllied { get; private set; }

    public string PrimarySuccessMessage1 { get; set; } = string.Empty;

    public string PrimarySuccessMessage2 { get; set; } = string.Empty;

    public string PrimaryFailureMessage1 { get; set; } = string.Empty;

    public string PrimaryFailureMessage2 { get; set; } = string.Empty;

    public string SecondarySuccessMessage1 { get; set; } = string.Empty;

    public string SecondarySuccessMessage2 { get; set; } = string.Empty;

    public byte[] MessageDelay { get; private set; }

    public byte[] Unk1A5 { get; private set; }

    public static TieTeam FromByteArray(byte[] array)
    {
        if (array == null)
        {
            throw new ArgumentNullException("array");
        }

        if (array.Length != TieTeam.Length)
        {
            throw new ArgumentOutOfRangeException("array");
        }

        var team = new TieTeam();

        team.Name = array.ReadFixedLengthString(0x00, 16);
        array.ReadUnknown(0x10, team.Unk010);

        for (int i = 0; i < team.TeamAllied.Length; i++)
        {
            team.TeamAllied[i] = (TieAllegeance)array[0x18 + i];
        }

        team.PrimarySuccessMessage1 = array.ReadFixedLengthString(0x22, 64);
        team.PrimarySuccessMessage2 = array.ReadFixedLengthString(0x62, 64);
        team.PrimaryFailureMessage1 = array.ReadFixedLengthString(0xA2, 64);
        team.PrimaryFailureMessage2 = array.ReadFixedLengthString(0xE2, 64);
        team.SecondarySuccessMessage1 = array.ReadFixedLengthString(0x122, 64);
        team.SecondarySuccessMessage2 = array.ReadFixedLengthString(0x162, 64);

        for (int i = 0; i < team.MessageDelay.Length; i++)
        {
            team.MessageDelay[i] = array[0x1A2 + i];
        }

        array.ReadUnknown(0x1A5, team.Unk1A5);

        return team;
    }

    public byte[] ToByteArray()
    {
        var array = new byte[TieTeam.Length];

        array.WriteFixedLengthString(0x00, this.Name, 16);
        array.WriteUnknown(0x10, this.Unk010);

        for (int i = 0; i < this.TeamAllied.Length; i++)
        {
            array[0x18 + i] = (byte)this.TeamAllied[i];
        }

        array.WriteFixedLengthString(0x22, this.PrimarySuccessMessage1, 64);
        array.WriteFixedLengthString(0x62, this.PrimarySuccessMessage2, 64);
        array.WriteFixedLengthString(0xA2, this.PrimaryFailureMessage1, 64);
        array.WriteFixedLengthString(0xE2, this.PrimaryFailureMessage2, 64);
        array.WriteFixedLengthString(0x122, this.SecondarySuccessMessage1, 64);
        array.WriteFixedLengthString(0x162, this.SecondarySuccessMessage2, 64);

        for (int i = 0; i < this.MessageDelay.Length; i++)
        {
            array[0x1A2 + i] = this.MessageDelay[i];
        }

        array.WriteUnknown(0x1A5, this.Unk1A5);

        return array;
    }

    public override string ToString()
    {
        return this.Name;
    }
}
