namespace JeremyAnsel.Xwa.Mission;

public class TieFlightGroup
{
    public const int Length = 0xE3E;

    public TieFlightGroup()
    {
        this.TacticalRoleUsed = new TieTacticalRoleUsed[2];
        this.TacticalRole = new TieTacticalRole[2];
        this.Unk083 = new byte[1];
        this.ArrivalTriggers = new TieTriggerPair[2];
        for (int i = 0; i < this.ArrivalTriggers.Length; i++)
        {
            this.ArrivalTriggers[i] = new TieTriggerPair();
        }

        this.Orders = new TieOrder[16];
        for (int i = 0; i < this.Orders.Length; i++)
        {
            this.Orders[i] = new TieOrder();
        }

        this.JumpTriggers = new TieTriggerPair[16];
        for (int i = 0; i < this.JumpTriggers.Length; i++)
        {
            this.JumpTriggers[i] = new TieTriggerPair();
        }

        this.Goals = new TieGoal[8];
        for (int i = 0; i < this.Goals.Length; i++)
        {
            this.Goals[i] = new TieGoal();
        }

        this.StartPoints = new TieWaypoint[4];
        for (int i = 0; i < this.StartPoints.Length; i++)
        {
            this.StartPoints[i] = new TieWaypoint();
        }

        this.StartPointRegions = new byte[4];
        this.UnkDAE = new byte[20];
        this.UnkDC3 = new byte[1];
        this.OptionalWarheads = new TieWarheadType[8];
        this.OptionalBeams = new TieBeamType[6];
        this.OptionalCounterMeasures = new TieCounterMeasureType[4];
        this.OptionalCraftsId = new byte[10];
        this.OptionalCraftsCount = new byte[10];
        this.OptionalCraftsWaves = new byte[10];
        this.UnkE11 = new byte[1];
        this.UnkE16 = new byte[40];
    }

    public string Name { get; set; } = string.Empty;

    public TieTacticalRoleUsed[] TacticalRoleUsed { get; private set; }

    public TieTacticalRole[] TacticalRole { get; private set; }

    public byte Comm { get; set; }

    public byte GlobalCargoIndex { get; set; }

    public byte SpecialCargoIndex { get; set; }

    public string M01BUnused { get; set; } = string.Empty;

    public string Cargo { get; set; } = string.Empty;

    public string SpecialCargo { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;

    public byte SpecialCraft { get; set; }

    public byte RandomSpecialCraft { get; set; }

    public byte CraftId { get; set; }

    public byte CraftsCount { get; set; }

    public TieFlightGroupStatus Status1 { get; set; }

    public TieWarheadType WarheadType { get; set; }

    public TieBeamType BeamType { get; set; }

    public byte Iff { get; set; }

    public byte Team { get; set; }

    public TieAIRank AIRank { get; set; }

    public byte Markings { get; set; }

    public byte Radio { get; set; }

    public byte M075Unused { get; set; }

    public TieFormationType FormationType { get; set; }

    public byte FormationSpacing { get; set; }

    public byte GlobalGroupId { get; set; }

    public byte M079Unused { get; set; }

    public byte WavesCount { get; set; }

    public byte WaveDelay { get; set; }

    public byte WaveContinuous { get; set; }

    public byte PlayerNumber { get; set; }

    public byte ArriveOnlyIfPlayer { get; set; }

    public byte PlayerCraft { get; set; }

    public byte Yaw { get; set; }

    public byte Pitch { get; set; }

    public byte Roll { get; set; }

    public byte[] Unk083 { get; private set; }

    public short LinkId { get; set; }

    public byte M086Unused { get; set; }

    public byte ArrivalDifficulty { get; set; }

    public TieTriggerPair[] ArrivalTriggers { get; private set; }

    public TieOperator ArrivalTriggersOperator { get; set; }

    public byte ArrivalRandomDelayMinutes { get; set; }

    public byte ArrivalDelayMinutes { get; set; }

    public byte ArrivalDelaySeconds { get; set; }

    public TieTriggerPair DepartureTrigger { get; set; } = new();

    public byte DepartureDelayMinutes { get; set; }

    public byte DepartureDelaySeconds { get; set; }

    public TieAbortCondition AbortCondition { get; set; }

    public byte ArrivalRandomDelaySeconds { get; set; }

    public short CurStartFG { get; set; }

    public byte StartFG { get; set; }

    public byte StartFGUsed { get; set; }

    public byte PrimaryStopFG { get; set; }

    public byte PrimaryStopFGUsed { get; set; }

    public byte SecondaryStopFG { get; set; }

    public byte SecondaryStopFGUsed { get; set; }

    public byte CaptureFG { get; set; }

    public byte CaptureFGUsed { get; set; }

    public TieOrder[] Orders { get; private set; }

    public TieTriggerPair[] JumpTriggers { get; private set; }

    public TieGoal[] Goals { get; private set; }

    public TieWaypoint[] StartPoints { get; private set; }

    public byte[] StartPointRegions { get; private set; }

    public byte[] UnkDAE { get; private set; }

    public byte WayShown { get; set; }

    public byte[] UnkDC3 { get; private set; }

    public byte WaveNumberingOff { get; set; }

    public byte MandatoryStopMin { get; set; }

    public byte MandatoryStopSec { get; set; }

    public TieCounterMeasureType CounterMeasuresType { get; set; }

    public byte CraftExplosionTime { get; set; }

    public TieFlightGroupStatus Status2 { get; set; }

    public byte GlobalUnitId { get; set; }

    public byte Handicap { get; set; }

    public TieWarheadType[] OptionalWarheads { get; private set; }

    public TieBeamType[] OptionalBeams { get; private set; }

    public TieCounterMeasureType[] OptionalCounterMeasures { get; private set; }

    public byte OptionalCraftCategory { get; set; }

    public byte[] OptionalCraftsId { get; private set; }

    public byte[] OptionalCraftsCount { get; private set; }

    public byte[] OptionalCraftsWaves { get; private set; }

    public string PilotVoice { get; set; } = string.Empty;

    public byte[] UnkE11 { get; private set; }

    public int PlanetId { get; set; }

    public byte[] UnkE16 { get; private set; }

    public static TieFlightGroup FromByteArray(byte[] array)
    {
        if (array == null)
        {
            throw new ArgumentNullException("array");
        }

        if (array.Length != Length)
        {
            throw new ArgumentOutOfRangeException("array");
        }

        var fg = new TieFlightGroup();

        fg.Name = array.ReadFixedLengthString(0x00, 20);

        for (int i = 0; i < fg.TacticalRoleUsed.Length; i++)
        {
            fg.TacticalRoleUsed[i] = (TieTacticalRoleUsed)array[0x14 + i];
        }

        for (int i = 0; i < fg.TacticalRole.Length; i++)
        {
            fg.TacticalRole[i] = (TieTacticalRole)array[0x16 + i];
        }

        fg.Comm = array[0x18];
        fg.GlobalCargoIndex = array[0x19];
        fg.SpecialCargoIndex = array[0x1A];
        fg.M01BUnused = array.ReadFixedLengthString(0x1B, 13);
        fg.Cargo = array.ReadFixedLengthString(0x28, 20);
        fg.SpecialCargo = array.ReadFixedLengthString(0x3C, 20);
        fg.Role = array.ReadFixedLengthString(0x50, 25);
        fg.SpecialCraft = array[0x69];
        fg.RandomSpecialCraft = array[0x6A];
        fg.CraftId = array[0x6B];
        fg.CraftsCount = array[0x6C];
        fg.Status1 = (TieFlightGroupStatus)array[0x6D];
        fg.WarheadType = (TieWarheadType)array[0x6E];
        fg.BeamType = (TieBeamType)array[0x6F];
        fg.Iff = array[0x70];
        fg.Team = array[0x71];
        fg.AIRank = (TieAIRank)array[0x72];
        fg.Markings = array[0x73];
        fg.Radio = array[0x74];
        fg.M075Unused = array[0x75];
        fg.FormationType = (TieFormationType)array[0x76];
        fg.FormationSpacing = array[0x77];
        fg.GlobalGroupId = array[0x78];
        fg.M079Unused = array[0x79];
        fg.WavesCount = array[0x7A];
        fg.WaveDelay = array[0x7B];
        fg.WaveContinuous = array[0x7C];
        fg.PlayerNumber = array[0x7D];
        fg.ArriveOnlyIfPlayer = array[0x7E];
        fg.PlayerCraft = array[0x7F];
        fg.Yaw = array[0x80];
        fg.Pitch = array[0x81];
        fg.Roll = array[0x82];
        array.ReadUnknown(0x83, fg.Unk083);
        fg.LinkId = BitConverter.ToInt16(array, 0x84);
        fg.M086Unused = array[0x86];
        fg.ArrivalDifficulty = array[0x87];

        for (int i = 0; i < fg.ArrivalTriggers.Length; i++)
        {
            fg.ArrivalTriggers[i] = TieTriggerPair.FromByteArray(array.Subarray(0x88, i, TieTriggerPair.Length));
        }

        fg.ArrivalTriggersOperator = (TieOperator)array[0xA8];
        fg.ArrivalRandomDelayMinutes = array[0xA9];
        fg.ArrivalDelayMinutes = array[0xAA];
        fg.ArrivalDelaySeconds = array[0xAB];
        fg.DepartureTrigger = TieTriggerPair.FromByteArray(array.Subarray(0xAC, TieTriggerPair.Length));
        fg.DepartureDelayMinutes = array[0xBC];
        fg.DepartureDelaySeconds = array[0xBD];
        fg.AbortCondition = (TieAbortCondition)array[0xBE];
        fg.ArrivalRandomDelaySeconds = array[0xBF];
        fg.CurStartFG = BitConverter.ToInt16(array, 0xC0);
        fg.StartFG = array[0xC2];
        fg.StartFGUsed = array[0xC3];
        fg.PrimaryStopFG = array[0xC4];
        fg.PrimaryStopFGUsed = array[0xC5];
        fg.SecondaryStopFG = array[0xC6];
        fg.SecondaryStopFGUsed = array[0xC7];
        fg.CaptureFG = array[0xC8];
        fg.CaptureFGUsed = array[0xC9];

        for (int i = 0; i < fg.Orders.Length; i++)
        {
            fg.Orders[i] = TieOrder.FromByteArray(array.Subarray(0xCA, i, TieOrder.Length));
        }

        for (int i = 0; i < fg.JumpTriggers.Length; i++)
        {
            fg.JumpTriggers[i] = TieTriggerPair.FromByteArray(array.Subarray(0xA0A, i, TieTriggerPair.Length));
        }

        for (int i = 0; i < fg.Goals.Length; i++)
        {
            fg.Goals[i] = TieGoal.FromByteArray(array.Subarray(0xB0A, i, TieGoal.Length));
        }

        for (int i = 0; i < fg.StartPoints.Length; i++)
        {
            fg.StartPoints[i] = TieWaypoint.FromByteArray(array.Subarray(0xD8A, i, TieWaypoint.Length));
        }

        for (int i = 0; i < fg.StartPointRegions.Length; i++)
        {
            fg.StartPointRegions[i] = array[0xDAA + i];
        }

        array.ReadUnknown(0xDAE, fg.UnkDAE);
        fg.WayShown = array[0xDC2];
        array.ReadUnknown(0xDC3, fg.UnkDC3);
        fg.WaveNumberingOff = array[0xDC4];
        fg.MandatoryStopMin = array[0xDC5];
        fg.MandatoryStopSec = array[0xDC6];
        fg.CounterMeasuresType = (TieCounterMeasureType)array[0xDC7];
        fg.CraftExplosionTime = array[0xDC8];
        fg.Status2 = (TieFlightGroupStatus)array[0xDC9];
        fg.GlobalUnitId = array[0xDCA];
        fg.Handicap = array[0xDCB];

        for (int i = 0; i < fg.OptionalWarheads.Length; i++)
        {
            fg.OptionalWarheads[i] = (TieWarheadType)array[0xDCC + i];
        }

        for (int i = 0; i < fg.OptionalBeams.Length; i++)
        {
            fg.OptionalBeams[i] = (TieBeamType)array[0xDD4 + i];
        }

        for (int i = 0; i < fg.OptionalCounterMeasures.Length; i++)
        {
            fg.OptionalCounterMeasures[i] = (TieCounterMeasureType)array[0xDDA + i];
        }

        fg.OptionalCraftCategory = array[0xDDE];

        for (int i = 0; i < fg.OptionalCraftsId.Length; i++)
        {
            fg.OptionalCraftsId[i] = array[0xDDF + i];
        }

        for (int i = 0; i < fg.OptionalCraftsCount.Length; i++)
        {
            fg.OptionalCraftsCount[i] = array[0xDE9 + i];
        }

        for (int i = 0; i < fg.OptionalCraftsWaves.Length; i++)
        {
            fg.OptionalCraftsWaves[i] = array[0xDF3 + i];
        }

        fg.PilotVoice = array.ReadFixedLengthString(0xDFD, 20);
        array.ReadUnknown(0xE11, fg.UnkE11);
        fg.PlanetId = BitConverter.ToInt32(array, 0xE12);
        array.ReadUnknown(0xE16, fg.UnkE16);

        return fg;
    }

    public byte[] ToByteArray()
    {
        var array = new byte[TieFlightGroup.Length];

        array.WriteFixedLengthString(0x00, this.Name, 20);

        for (int i = 0; i < this.TacticalRoleUsed.Length; i++)
        {
            array[0x14 + i] = (byte)this.TacticalRoleUsed[i];
        }

        for (int i = 0; i < this.TacticalRole.Length; i++)
        {
            array[0x16 + i] = (byte)this.TacticalRole[i];
        }

        array[0x18] = this.Comm;
        array[0x19] = this.GlobalCargoIndex;
        array[0x1A] = this.SpecialCargoIndex;
        array.WriteFixedLengthString(0x1B, this.M01BUnused, 13);
        array.WriteFixedLengthString(0x28, this.Cargo, 20);
        array.WriteFixedLengthString(0x3C, this.SpecialCargo, 20);
        array.WriteFixedLengthString(0x50, this.Role, 25);
        array[0x69] = this.SpecialCraft;
        array[0x6A] = this.RandomSpecialCraft;
        array[0x6B] = this.CraftId;
        array[0x6C] = this.CraftsCount;
        array[0x6D] = (byte)this.Status1;
        array[0x6E] = (byte)this.WarheadType;
        array[0x6F] = (byte)this.BeamType;
        array[0x70] = this.Iff;
        array[0x71] = this.Team;
        array[0x72] = (byte)this.AIRank;
        array[0x73] = this.Markings;
        array[0x74] = this.Radio;
        array[0x75] = this.M075Unused;
        array[0x76] = (byte)this.FormationType;
        array[0x77] = this.FormationSpacing;
        array[0x78] = this.GlobalGroupId;
        array[0x79] = this.M079Unused;
        array[0x7A] = this.WavesCount;
        array[0x7B] = this.WaveDelay;
        array[0x7C] = this.WaveContinuous;
        array[0x7D] = this.PlayerNumber;
        array[0x7E] = this.ArriveOnlyIfPlayer;
        array[0x7F] = this.PlayerCraft;
        array[0x80] = this.Yaw;
        array[0x81] = this.Pitch;
        array[0x82] = this.Roll;
        array.WriteUnknown(0x83, this.Unk083);
        BitConverter.GetBytes(this.LinkId).CopyTo(array, 0x84);
        array[0x86] = this.M086Unused;
        array[0x87] = this.ArrivalDifficulty;

        for (int i = 0; i < this.ArrivalTriggers.Length; i++)
        {
            (this.ArrivalTriggers[i] ?? new TieTriggerPair()).ToByteArray().CopyTo(array, 0x88 + i * TieTriggerPair.Length);
        }

        array[0xA8] = (byte)this.ArrivalTriggersOperator;
        array[0xA9] = this.ArrivalRandomDelayMinutes;
        array[0xAA] = this.ArrivalDelayMinutes;
        array[0xAB] = this.ArrivalDelaySeconds;
        (this.DepartureTrigger ?? new TieTriggerPair()).ToByteArray().CopyTo(array, 0xAC);
        array[0xBC] = this.DepartureDelayMinutes;
        array[0xBD] = this.DepartureDelaySeconds;
        array[0xBE] = (byte)this.AbortCondition;
        array[0xBF] = this.ArrivalRandomDelaySeconds;
        BitConverter.GetBytes(this.CurStartFG).CopyTo(array, 0xC0);
        array[0xC2] = this.StartFG;
        array[0xC3] = this.StartFGUsed;
        array[0xC4] = this.PrimaryStopFG;
        array[0xC5] = this.PrimaryStopFGUsed;
        array[0xC6] = this.SecondaryStopFG;
        array[0xC7] = this.SecondaryStopFGUsed;
        array[0xC8] = this.CaptureFG;
        array[0xC9] = this.CaptureFGUsed;

        for (int i = 0; i < this.Orders.Length; i++)
        {
            (this.Orders[i] ?? new TieOrder()).ToByteArray().CopyTo(array, 0xCA + i * TieOrder.Length);
        }

        for (int i = 0; i < this.JumpTriggers.Length; i++)
        {
            (this.JumpTriggers[i] ?? new TieTriggerPair()).ToByteArray().CopyTo(array, 0xA0A + i * TieTriggerPair.Length);
        }

        for (int i = 0; i < this.Goals.Length; i++)
        {
            (this.Goals[i] ?? new TieGoal()).ToByteArray().CopyTo(array, 0xB0A + i * TieGoal.Length);
        }

        for (int i = 0; i < this.StartPoints.Length; i++)
        {
            (this.StartPoints[i] ?? new TieWaypoint()).ToByteArray().CopyTo(array, 0xD8A + i * TieWaypoint.Length);
        }

        for (int i = 0; i < this.StartPointRegions.Length; i++)
        {
            array[0xDAA + i] = this.StartPointRegions[i];
        }

        array.WriteUnknown(0xDAE, this.UnkDAE);
        array[0xDC2] = this.WayShown;
        array.WriteUnknown(0xDC3, this.UnkDC3);
        array[0xDC4] = this.WaveNumberingOff;
        array[0xDC5] = this.MandatoryStopMin;
        array[0xDC6] = this.MandatoryStopSec;
        array[0xDC7] = (byte)this.CounterMeasuresType;
        array[0xDC8] = this.CraftExplosionTime;
        array[0xDC9] = (byte)this.Status2;
        array[0xDCA] = this.GlobalUnitId;
        array[0xDCB] = this.Handicap;

        for (int i = 0; i < this.OptionalWarheads.Length; i++)
        {
            array[0xDCC + i] = (byte)this.OptionalWarheads[i];
        }

        for (int i = 0; i < this.OptionalBeams.Length; i++)
        {
            array[0xDD4 + i] = (byte)this.OptionalBeams[i];
        }

        for (int i = 0; i < this.OptionalCounterMeasures.Length; i++)
        {
            array[0xDDA + i] = (byte)this.OptionalCounterMeasures[i];
        }

        array[0xDDE] = this.OptionalCraftCategory;

        for (int i = 0; i < this.OptionalCraftsId.Length; i++)
        {
            array[0xDDF + i] = this.OptionalCraftsId[i];
        }

        for (int i = 0; i < this.OptionalCraftsCount.Length; i++)
        {
            array[0xDE9 + i] = this.OptionalCraftsCount[i];
        }

        for (int i = 0; i < this.OptionalCraftsWaves.Length; i++)
        {
            array[0xDF3 + i] = this.OptionalCraftsWaves[i];
        }

        array.WriteFixedLengthString(0xDFD, this.PilotVoice, 20);
        array.WriteUnknown(0xE11, this.UnkE11);
        BitConverter.GetBytes(this.PlanetId).CopyTo(array, 0xE12);
        array.WriteUnknown(0xE16, this.UnkE16);

        return array;
    }

    public override string ToString()
    {
        return this.Name;
    }
}
