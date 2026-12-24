using Godot;
using WriteOff.Core.Story;
using WriteOff.Game.Common;

namespace WriteOff.Game.Bay;

/// <summary>
/// Draws the corkboard for what the player has found: a framed cork on two legs, each ship's name over its column, a
/// card for each pin, and the strings between them.
/// </summary>
public static class BoardBuild
{
    private const float Border = 0.12f;
    private const float FrameDepth = 0.1f;
    private const float LegHeight = 1.5f;
    private const float LegWidth = 0.2f;
    private const float LegInset = 0.4f;
    private const float HeadingPixel = 0.004f;
    private const float HeadingLift = 0.02f;
    private const int HeadingFont = 40;
    private const int HeadingOutline = 10;

    public static Node3D Of(EvidenceBoard board, BoardTunables tunables, BoardLook look)
    {
        var spread = BoardLayout.Spread(board.Groups, tunables);
        var hang = new BoardHang(new Node3D { Name = "Hang" }, spread, board.Held, tunables, look);
        Backing(hang);
        foreach (var heading in spread.Headings)
        {
            hang.Root.AddChild(Heading(hang, heading));
        }

        BoardCards.AddTo(hang);
        BoardStrings.AddTo(hang, board.Strings);
        return hang.Root;
    }

    // The frame behind the cork, the cork itself, and the two legs the frame stands on.
    private static void Backing(BoardHang hang)
    {
        var size = hang.Spread.Size.ToGodot();
        var middle = new Vector3(0, size.Y / 2, 0);
        var framed = new Vector3(size.X + (2 * Border), size.Y + (2 * Border), FrameDepth);
        hang.Root.AddChild(BoardBox.Of(framed, middle + new Vector3(0, 0, -FrameDepth / 2), hang.Look.Frame));
        hang.Root.AddChild(BoardBox.Of(new Vector3(size.X, size.Y, BoardHang.CorkDepth), middle, hang.Look.Cork));
        foreach (var side in new[] { -1, 1 })
        {
            var leg = new Vector3(side * ((size.X / 2) - LegInset), -LegHeight / 2, -FrameDepth);
            hang.Root.AddChild(BoardBox.Of(new Vector3(LegWidth, LegHeight, LegWidth), leg, hang.Look.Frame));
        }
    }

    private static Label3D Heading(BoardHang hang, PlacedHeading heading) => new()
    {
        Text = heading.Title,
        PixelSize = HeadingPixel,
        FontSize = HeadingFont,
        Modulate = Colors.White,
        OutlineModulate = Colors.Black,
        OutlineSize = HeadingOutline,
        AutowrapMode = TextServer.AutowrapMode.WordSmart,
        Width = (hang.Tunables.ColumnWidth - 0.1f) / HeadingPixel,
        Position = hang.Point(heading.At, HeadingLift),
    };
}
