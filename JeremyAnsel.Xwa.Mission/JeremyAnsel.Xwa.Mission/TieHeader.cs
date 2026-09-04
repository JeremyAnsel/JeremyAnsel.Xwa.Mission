namespace JeremyAnsel.Xwa.Mission;

public class TieHeader
{
    public const int Length = 0x23EA;

    public TieHeader()
    {
        this.MissionVariables = new byte[8];
        this.IffNames = new string[4];
        this.Regions = new TieRegion[4];
        for (int i = 0; i < this.Regions.Length; i++)
        {
            this.Regions[i] = new TieRegion();
        }

        this.GlobalCargos = new TieGlobalCargo[16];
        for (int i = 0; i < this.GlobalCargos.Length; i++)
        {
            this.GlobalCargos[i] = new TieGlobalCargo();
        }

        this.Sets = new TieSet[32];
        for (int i = 0; i < this.Sets.Length; i++)
        {
            this.Sets[i] = new TieSet();
        }

        this.SquadronsInfos = new TieSquadron[40];
        for (int i = 0; i < this.SquadronsInfos.Length; i++)
        {
            this.SquadronsInfos[i] = new TieSquadron();
        }

        this.Unk23AC = new byte[1];
        this.Unk23AE = new byte[60];
    }

    public byte TimeMin { get; set; }

    public byte TimeSec { get; set; }

    public byte WinType { get; set; }

    public byte BackdropSeed { get; set; }

    public byte Rescue { get; set; }

    public byte AllWayShown { get; set; }

    public byte[] MissionVariables { get; set; }

    public string[] IffNames { get; private set; }

    public TieRegion[] Regions { get; private set; }

    public TieGlobalCargo[] GlobalCargos { get; private set; }

    public TieSet[] Sets { get; private set; }

    public TieSquadron[] SquadronsInfos { get; private set; }

    public TieMissionType MissionType { get; set; }

    public byte IsGoalMelee { get; set; }

    public byte TimeLimit { get; set; }

    public byte EndImmediately { get; set; }

    public TieTacticalOfficer TacticalOfficer { get; set; }

    public byte BriefingLogo { get; set; }

    public byte[] Unk23AC { get; private set; }

    public byte BriefingCodeSizeType { get; set; }

    public byte[] Unk23AE { get; private set; }

    public static TieHeader FromByteArray(byte[] array)
    {
        if (array == null)
        {
            throw new ArgumentNullException("array");
        }

        if (array.Length != Length)
        {
            throw new ArgumentOutOfRangeException("array");
        }

        var header = new TieHeader();

        header.TimeMin = array[0x00];
        header.TimeSec = array[0x01];
        header.WinType = array[0x02];
        header.BackdropSeed = array[0x03];
        header.Rescue = array[0x04];
        header.AllWayShown = array[0x05];
        header.MissionVariables = array.Subarray(0x06, 8);

        for (int i = 0; i < header.IffNames.Length; i++)
        {
            header.IffNames[i] = array.ReadFixedLengthString(0x0E, i, 20);
        }

        for (int i = 0; i < header.Regions.Length; i++)
        {
            header.Regions[i] = TieRegion.FromByteArray(array.Subarray(0x5E, i, TieRegion.Length));
        }

        for (int i = 0; i < header.GlobalCargos.Length; i++)
        {
            header.GlobalCargos[i] = TieGlobalCargo.FromByteArray(array.Subarray(0x026E, i, TieGlobalCargo.Length));
        }

        for (int i = 0; i < header.Sets.Length; i++)
        {
            header.Sets[i] = TieSet.FromByteArray(array.Subarray(0x0B2E, i, TieSet.Length));
        }

        for (int i = 0; i < header.SquadronsInfos.Length; i++)
        {
            header.SquadronsInfos[i] = TieSquadron.FromByteArray(array.Subarray(0x160E, i, TieSquadron.Length));
        }

        header.MissionType = (TieMissionType)array[0x23A6];
        header.IsGoalMelee = array[0x23A7];
        header.TimeLimit = array[0x23A8];
        header.EndImmediately = array[0x23A9];
        header.TacticalOfficer = (TieTacticalOfficer)array[0x23AA];
        header.BriefingLogo = array[0x23AB];
        array.ReadUnknown(0x23AC, header.Unk23AC);
        header.BriefingCodeSizeType = array[0x23AD];
        array.ReadUnknown(0x23AE, header.Unk23AE);

        return header;
    }

    public byte[] ToByteArray()
    {
        var array = new byte[Length];

        array[0x00] = this.TimeMin;
        array[0x01] = this.TimeSec;
        array[0x02] = this.WinType;
        array[0x03] = this.BackdropSeed;
        array[0x04] = this.Rescue;
        array[0x05] = this.AllWayShown;
        this.MissionVariables.CopyTo(array, 0x06);

        for (int i = 0; i < this.IffNames.Length; i++)
        {
            array.WriteFixedLengthString(0x0E, i, this.IffNames[i], 20);
        }

        for (int i = 0; i < this.Regions.Length; i++)
        {
            (this.Regions[i] ?? new TieRegion()).ToByteArray().CopyTo(array, 0x5E + i * TieRegion.Length);
        }

        for (int i = 0; i < this.GlobalCargos.Length; i++)
        {
            (this.GlobalCargos[i] ?? new TieGlobalCargo()).ToByteArray().CopyTo(array, 0x026E + i * TieGlobalCargo.Length);
        }

        for (int i = 0; i < this.Sets.Length; i++)
        {
            (this.Sets[i] ?? new TieSet()).ToByteArray().CopyTo(array, 0x0B2E + i * TieSet.Length);
        }

        for (int i = 0; i < this.SquadronsInfos.Length; i++)
        {
            (this.SquadronsInfos[i] ?? new TieSquadron()).ToByteArray().CopyTo(array, 0x160E + i * TieSquadron.Length);
        }

        array[0x23A6] = (byte)this.MissionType;
        array[0x23A7] = this.IsGoalMelee;
        array[0x23A8] = this.TimeLimit;
        array[0x23A9] = this.EndImmediately;
        array[0x23AA] = (byte)this.TacticalOfficer;
        array[0x23AB] = this.BriefingLogo;
        array.WriteUnknown(0x23AC, this.Unk23AC);
        array[0x23AD] = this.BriefingCodeSizeType;
        array.WriteUnknown(0x23AE, this.Unk23AE);

        return array;
    }
}
