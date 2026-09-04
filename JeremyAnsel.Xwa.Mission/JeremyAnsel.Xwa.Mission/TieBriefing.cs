namespace JeremyAnsel.Xwa.Mission;

public class TieBriefing
{
    public TieBriefing()
    {
        this.Crafts = new TieBriefingCraft[192];
        for (int i = 0; i < this.Crafts.Length; i++)
        {
            this.Crafts[i] = new TieBriefingCraft();
        }

        this.AppliesToTeams = new byte[10];
        this.Tags = new string[128];
        this.Strings = new string[128];
    }

    public TieBriefingCode Code { get; set; } = new();

    public TieBriefingCraft[] Crafts { get; private set; }

    public byte[] AppliesToTeams { get; private set; }

    public string[] Tags { get; private set; }

    public string[] Strings { get; private set; }

    public List<TieBriefingCommandItem> Parse()
    {
        var items = new List<TieBriefingCommandItem>();
        int index = 0;

        while (true)
        {
            TieBriefingCommandItem item = new();

            item.Time = Code.Code[index];
            index++;
            item.BriefingCommand = (TieBriefingCommand)Code.Code[index];
            index++;
            item.Parameter = 0;

            switch (item.BriefingCommand)
            {
                case TieBriefingCommand.None:
                    item.BriefingCommand = TieBriefingCommand.BriefingEnd;
                    item.Time = 0x270F;
                    break;

                case TieBriefingCommand.BriefingTitle:
                case TieBriefingCommand.BriefingText:
                case TieBriefingCommand.FlightGroupTags1:
                case TieBriefingCommand.FlightGroupTags2:
                case TieBriefingCommand.FlightGroupTags3:
                case TieBriefingCommand.FlightGroupTags4:
                case TieBriefingCommand.FlightGroupTags5:
                case TieBriefingCommand.FlightGroupTags6:
                case TieBriefingCommand.FlightGroupTags7:
                case TieBriefingCommand.FlightGroupTags8:
                case TieBriefingCommand.ChangeRegion:
                    item.Parameter = Code.Code[index];
                    index++;
                    item.X = 0;
                    item.Y = 0;
                    break;

                case TieBriefingCommand.MoveMap:
                case TieBriefingCommand.ScaleMap:
                    item.X = Code.Code[index];
                    index++;
                    item.Y = Code.Code[index];
                    index++;
                    break;

                case TieBriefingCommand.TextTag1:
                case TieBriefingCommand.TextTag2:
                case TieBriefingCommand.TextTag3:
                case TieBriefingCommand.TextTag4:
                case TieBriefingCommand.TextTag5:
                case TieBriefingCommand.TextTag6:
                case TieBriefingCommand.TextTag7:
                case TieBriefingCommand.TextTag8:
                    item.Parameter = Code.Code[index];
                    index++;
                    item.X = Code.Code[index];
                    index++;
                    item.Y = Code.Code[index];
                    index++;
                    item.ColorIndex = Code.Code[index];
                    index++;
                    break;

                case TieBriefingCommand.NewIcon:
                    item.Parameter = Code.Code[index];
                    index++;
                    item.CraftId = (byte)Code.Code[index];
                    index++;
                    item.ColorIndex = Code.Code[index];
                    index++;
                    break;

                case TieBriefingCommand.ShowShipData:
                    item.Parameter = Code.Code[index];
                    index++;
                    item.IconIndex = Code.Code[index];
                    index++;
                    break;

                case TieBriefingCommand.MoveIcon:
                    item.Parameter = Code.Code[index];
                    index++;
                    item.X = Code.Code[index];
                    index++;
                    item.Y = Code.Code[index];
                    index++;
                    break;

                case TieBriefingCommand.RotateIcon:
                    item.Parameter = Code.Code[index];
                    index++;
                    item.Rotation = (TieBriefingIconRotation)Code.Code[index];
                    index++;
                    break;
            }

            if (index >= Code.CodeLength - 1 || index >= Code.Code.Length - 1)
            {
                break;
            }

            items.Add(item);
        }

        return items;
    }
}
