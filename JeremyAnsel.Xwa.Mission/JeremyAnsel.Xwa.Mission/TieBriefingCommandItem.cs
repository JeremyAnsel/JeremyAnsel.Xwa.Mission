using System.Text;

namespace JeremyAnsel.Xwa.Mission;

public struct TieBriefingCommandItem
{
    public short Time;

    public TieBriefingCommand BriefingCommand;

    public byte CraftId;

    public TieBriefingIconRotation Rotation;

    public short IconIndex;

    public short Parameter;

    public short ColorIndex;

    public short X;

    public short Y;

    public override string ToString()
    {
        switch (BriefingCommand)
        {
            case TieBriefingCommand.None:
                return $"{0x270F} {TieBriefingCommand.BriefingEnd}";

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
                return $"{Time} {BriefingCommand} {Parameter}";

            case TieBriefingCommand.MoveMap:
            case TieBriefingCommand.ScaleMap:
                return $"{Time} {BriefingCommand} {X} {Y}";

            case TieBriefingCommand.TextTag1:
            case TieBriefingCommand.TextTag2:
            case TieBriefingCommand.TextTag3:
            case TieBriefingCommand.TextTag4:
            case TieBriefingCommand.TextTag5:
            case TieBriefingCommand.TextTag6:
            case TieBriefingCommand.TextTag7:
            case TieBriefingCommand.TextTag8:
                return $"{Time} {BriefingCommand} {Parameter} {X} {Y} {ColorIndex}";

            case TieBriefingCommand.NewIcon:
                return $"{Time} {BriefingCommand} {Parameter} {CraftId} {ColorIndex}";

            case TieBriefingCommand.ShowShipData:
                return $"{Time} {BriefingCommand} {Parameter} {IconIndex}";

            case TieBriefingCommand.MoveIcon:
                return $"{Time} {BriefingCommand} {Parameter} {X} {Y}";

            case TieBriefingCommand.RotateIcon:
                return $"{Time} {BriefingCommand} {Parameter} {Rotation}";
        }

        return base.ToString()!;
    }
}
