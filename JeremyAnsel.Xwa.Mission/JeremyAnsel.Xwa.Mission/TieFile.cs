using System.Text;

namespace JeremyAnsel.Xwa.Mission;

public class TieFile
{
    public TieFile()
    {
        this.FlightGroups = new List<TieFlightGroup>(192);
        this.RadioMessages = new TieRadioMessage[64];
        this.GlobalGoals = new TieGlobalGoal[10, 7];
        this.Teams = new TieTeam[10];

        this.Briefings = new TieBriefing[2];
        for (int i = 0; i < this.Briefings.Length; i++)
        {
            this.Briefings[i] = new TieBriefing();
        }

        this.BriefingMessagesComments = new string[128];
        this.RadioMessagesComments = new string[64];
        this.Comments = new string[70];
        this.OverrideStrings = new List<string[,]>(192);
        this.GlobalOverrideStrings = new string[10, 7, 4, 3];
        this.AIOverrideStrings = new string[192, 4, 4];

        this.TieVersion = 0x12;
        this.Header.BriefingCodeSizeType = 0x62;
    }

    public string FileName { get; private set; } = string.Empty;

    public string Name
    {
        get
        {
            return Path.GetFileNameWithoutExtension(this.FileName);
        }
    }

    public short TieVersion { get; set; }

    public TieHeader Header { get; set; } = new();

    public IList<TieFlightGroup> FlightGroups { get; private set; }

    public TieRadioMessage[] RadioMessages { get; private set; }

    public TieGlobalGoal[,] GlobalGoals { get; private set; }

    public TieTeam[] Teams { get; private set; }

    public TieBriefing[] Briefings { get; private set; }

    public string Note { get; set; } = string.Empty;

    public string[] BriefingMessagesComments { get; private set; }

    public string[] RadioMessagesComments { get; private set; }

    public string[] Comments { get; private set; }

    public string DescriptionComment { get; set; } = string.Empty;

    public string WinDebriefingComment { get; set; } = string.Empty;

    public string LostDebriefingComment { get; set; } = string.Empty;

    public IList<string[,]> OverrideStrings { get; private set; }

    public string[,,,] GlobalOverrideStrings { get; private set; }

    public string[,,] AIOverrideStrings { get; private set; }

    public string WinDebriefing { get; set; } = string.Empty;

    public string LostDebriefing { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public static TieFile FromStream(Stream stream)
    {
        var mission = new TieFile();

        using (BinaryReader file = new(stream, Encoding.ASCII, true))
        {
            mission.TieVersion = file.ReadInt16();

            if (!new short[] { -1, 0x0C, 0x0E, 0x0F, 0x10, 0x11, 0x12 }
                .Contains(mission.TieVersion))
            {
                throw new ArgumentException("invalid file", "fileName");
            }

            if (mission.TieVersion != 0x12)
            {
                throw new ArgumentException("invalid file", "fileName");
            }

            short flightGroupsCount = file.ReadInt16();
            short radioMessagesCount = file.ReadInt16();

            mission.Header = TieHeader.FromByteArray(file.ReadBytes(TieHeader.Length));

            for (int i = 0; i < flightGroupsCount; i++)
            {
                mission.FlightGroups.Add(TieFlightGroup.FromByteArray(file.ReadBytes(TieFlightGroup.Length)));
            }

            for (int i = 0; i < radioMessagesCount; i++)
            {
                short id = file.ReadInt16();

                mission.RadioMessages[id] = TieRadioMessage.FromByteArray(file.ReadBytes(TieRadioMessage.Length));
            }

            for (int i = 0; i < 10; i++)
            {
                short count = file.ReadInt16();

                for (int j = 0; j < count; j++)
                {
                    mission.GlobalGoals[i, j] = TieGlobalGoal.FromByteArray(file.ReadBytes(TieGlobalGoal.Length));
                }
            }

            for (int i = 0; i < 10; i++)
            {
                if (file.ReadInt16() == 0)
                {
                    continue;
                }

                mission.Teams[i] = TieTeam.FromByteArray(file.ReadBytes(TieTeam.Length));
            }

            for (int i = 0; i < 2; i++)
            {
                var briefing = new TieBriefing();

                briefing.Code = TieBriefingCode.FromByteArray(file.ReadBytes(mission.Header.BriefingCodeSizeType == 0x62 ? TieBriefingCode.LengthType1 : TieBriefingCode.LengthType2));

                for (int j = 0; j < briefing.Crafts.Length; j++)
                {
                    briefing.Crafts[j] = TieBriefingCraft.FromByteArray(file.ReadBytes(TieBriefingCraft.Length));
                }

                for (int j = 0; j < briefing.AppliesToTeams.Length; j++)
                {
                    briefing.AppliesToTeams[j] = file.ReadByte();
                }

                for (int j = 0; j < briefing.Tags.Length; j++)
                {
                    briefing.Tags[j] = file.ReadVariableLengthString();
                }

                for (int j = 0; j < briefing.Strings.Length; j++)
                {
                    briefing.Strings[j] = file.ReadVariableLengthString();
                }

                mission.Briefings[i] = briefing;
            }

            // TODO: sidenotes
            mission.Note = file.ReadFixedLengthString(0x187C);

            for (int i = 0; i < 128; i++)
            {
                mission.BriefingMessagesComments[i] = file.ReadFixedLengthString(100);
            }

            for (int i = 0; i < 64; i++)
            {
                mission.RadioMessagesComments[i] = file.ReadFixedLengthString(100);
            }

            for (int i = 0; i < 70; i++)
            {
                mission.Comments[i] = file.ReadFixedLengthString(100);
            }

            mission.DescriptionComment = file.ReadFixedLengthString(100);
            mission.WinDebriefingComment = file.ReadFixedLengthString(100);
            mission.LostDebriefingComment = file.ReadFixedLengthString(100);

            for (int id = 0; id < flightGroupsCount; id++)
            {
                string[,] strings = new string[8, 3];

                for (int i = 0; i < 8; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        strings[i, j] = file.ReadFixedLengthStringOrNull(64);
                    }
                }

                mission.OverrideStrings.Add(strings);
            }

            for (int id = 0; id < 10; id++)
            {
                for (int i = 0; i < 7; i++)
                {
                    for (int j = 0; j < 4; j++)
                    {
                        for (int k = 0; k < 3; k++)
                        {
                            mission.GlobalOverrideStrings[id, i, j, k] = file.ReadFixedLengthStringOrNull(64);
                        }
                    }
                }
            }

            for (int id = 0; id < 192; id++)
            {
                for (int i = 0; i < 4; i++)
                {
                    for (int j = 0; j < 4; j++)
                    {
                        mission.AIOverrideStrings[id, i, j] = file.ReadFixedLengthStringOrNull(64);
                    }
                }
            }

            mission.WinDebriefing = file.ReadFixedLengthString(4096);
            mission.LostDebriefing = file.ReadFixedLengthString(4096);
            mission.Description = file.ReadFixedLengthString(4096);

            if (file.BaseStream.Position != file.BaseStream.Length)
            {
                throw new InvalidDataException("End of file not reached.");
            }
        }

        return mission;
    }

    public static TieFile FromFile(string fileName)
    {
        TieFile mission;

        using (FileStream filestream = new(fileName, FileMode.Open, FileAccess.Read))
        {
            mission = FromStream(filestream);
            mission.FileName = fileName;
        }

        return mission;
    }

    public void Save(Stream stream)
    {
        using BinaryWriter file = new BinaryWriter(stream, Encoding.ASCII, true);
        file.Write(this.TieVersion);
        file.Write((short)this.FlightGroups.Count);
        file.Write((short)this.RadioMessages.Count(t => t != null));
        file.Write((this.Header ?? new TieHeader()).ToByteArray());

        for (int i = 0; i < this.FlightGroups.Count; i++)
        {
            file.Write((this.FlightGroups[i] ?? new TieFlightGroup()).ToByteArray());
        }

        for (int i = 0; i < this.RadioMessages.Length; i++)
        {
            if (this.RadioMessages[i] == null)
            {
                continue;
            }

            file.Write((short)i);
            file.Write(this.RadioMessages[i].ToByteArray());
        }

        for (int i = 0; i < 10; i++)
        {
            int count = 7;

            for (int j = 0; j < 7; j++)
            {
                if (this.GlobalGoals[i, j] == null)
                {
                    count = j;
                    break;
                }
            }

            file.Write((short)count);

            for (int j = 0; j < count; j++)
            {
                file.Write(this.GlobalGoals[i, j].ToByteArray());
            }
        }

        for (int i = 0; i < 10; i++)
        {
            if (this.Teams[i] == null)
            {
                file.Write((short)0);
            }
            else
            {
                file.Write((short)1);
                file.Write(this.Teams[i].ToByteArray());
            }
        }

        for (int i = 0; i < 2; i++)
        {
            var briefing = this.Briefings[i] ?? new TieBriefing();

            file.Write((briefing.Code ?? new TieBriefingCode()).ToByteArray((this.Header ?? new TieHeader()).BriefingCodeSizeType == 0x62 ? 0 : 1));

            for (int j = 0; j < briefing.Crafts.Length; j++)
            {
                file.Write((briefing.Crafts[j] ?? new TieBriefingCraft()).ToByteArray());
            }

            for (int j = 0; j < briefing.AppliesToTeams.Length; j++)
            {
                file.Write(briefing.AppliesToTeams[j]);
            }

            for (int j = 0; j < briefing.Tags.Length; j++)
            {
                file.WriteVariableLengthString(briefing.Tags[j]);
            }

            for (int j = 0; j < briefing.Strings.Length; j++)
            {
                file.WriteVariableLengthString(briefing.Strings[j]);
            }
        }

        file.WriteFixedLengthString(this.Note, 0x187C);

        for (int i = 0; i < 128; i++)
        {
            file.WriteFixedLengthString(this.BriefingMessagesComments[i], 100);
        }

        for (int i = 0; i < 64; i++)
        {
            file.WriteFixedLengthString(this.RadioMessagesComments[i], 100);
        }

        for (int i = 0; i < 70; i++)
        {
            file.WriteFixedLengthString(this.Comments[i], 100);
        }

        file.WriteFixedLengthString(this.DescriptionComment, 100);
        file.WriteFixedLengthString(this.WinDebriefingComment, 100);
        file.WriteFixedLengthString(this.LostDebriefingComment, 100);

        for (int id = 0; id < this.OverrideStrings.Count; id++)
        {
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    file.WriteFixedLengthStringOrNull(this.OverrideStrings[id][i, j], 64);
                }
            }
        }

        for (int id = 0; id < 10; id++)
        {
            for (int i = 0; i < 7; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    for (int k = 0; k < 3; k++)
                    {
                        file.WriteFixedLengthStringOrNull(this.GlobalOverrideStrings[id, i, j, k], 64);
                    }
                }
            }
        }

        for (int id = 0; id < 192; id++)
        {
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    file.WriteFixedLengthStringOrNull(this.AIOverrideStrings[id, i, j], 64);
                }
            }
        }

        file.WriteFixedLengthString(this.WinDebriefing, 4096);
        file.WriteFixedLengthString(this.LostDebriefing, 4096);
        file.WriteFixedLengthString(this.Description, 4096);
    }

    public void Save(string fileName)
    {
        using (FileStream filestream = new(fileName, FileMode.Create, FileAccess.Write))
        {
            Save(filestream);
        }

        this.FileName = fileName;
    }
}
