using Godot;
using WriteOff.Core.Story;
using WriteOff.Game.Common;

namespace WriteOff.Game.Bay;

/// <summary>
/// Draws the corkboard for what the player has found: a framed cork that hangs by brackets on the outcrop of rock
/// behind the workshop bench, each ship's name over its column, a card for each pin, and the strings between them.
/// </summary>
public static class BoardBuild
{
    private const float Border = 0.12f;
    private const float HeadingPixel = 0.004f;
    private const float HeadingLift = 0.02f;
    private const int HeadingFont = 40;
    private const int HeadingOutline = 10;

    public static Node3D Of(EvidenceBoard board, BoardKit kit)
    {
        var spread = BoardLayout.Spread(board.Groups, kit.Tunables);
        var hang = new BoardHang(new Node3D { Name = "Hang" }, spread, board.Held, kit.Tunables, kit.Look);
        Backing(hang);
        BoardBrackets.AddTo(hang, kit.Wall);
        foreach (var heading in spread.Headings)
        {
            hang.Root.AddChild(Heading(hang, heading));
        }

        BoardCards.AddTo(hang);
        BoardStrings.AddTo(hang, board.Strings);
        return hang.Root;
    }

    // The frame behind the cork, and the cork itself.
    private static void Backing(BoardHang hang)
    {
        var size = hang.Spread.Size.ToGodot();
        var middle = new Vector3(0, size.Y / 2, 0);
        var depth = BoardHang.FrameDepth;
        var framed = new Vector3(size.X + (2 * Border), size.Y + (2 * Border), depth);
        hang.Root.AddChild(BoardBox.Of(framed, middle + new Vector3(0, 0, -depth / 2), hang.Look.Frame));
        hang.Root.AddChild(BoardBox.Of(new Vector3(size.X, size.Y, BoardHang.CorkDepth), middle, hang.Look.Cork));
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
