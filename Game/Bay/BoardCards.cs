using Godot;
using WriteOff.Core.Story;
using WriteOff.Game.Common;

namespace WriteOff.Game.Bay;

/// <summary>
/// The cards pinned to the cork. A card is a solid body the crosshair can rest on, with the found item's words on it,
/// and a pin head at its top that turns another colour while the player holds that pin to draw a string from it.
/// </summary>
public static class BoardCards
{
    // How far the pin head's middle is below its card's top edge, in metres.
    private const float HeadDrop = 0.1f;
    private const float CardDepth = 0.02f;
    private const float CardLift = 0.02f;
    private const float HeadSize = 0.12f;
    private const float HeadLift = 0.06f;
    private const float WordsLift = 0.04f;
    private const float WordsPixel = 0.0035f;
    private const float Gutter = 0.08f;
    private const float PictureShare = 0.45f;
    private const int WordsFont = 24;
    private const string PhotoHeading = "PHOTO";

    public static void AddTo(BoardHang hang)
    {
        foreach (var placed in hang.Spread.Pins)
        {
            hang.Root.AddChild(Card(hang, placed));
        }
    }

    private static PinBody Card(BoardHang hang, PlacedPin placed)
    {
        var tunables = hang.Tunables;
        var face = new Vector3(tunables.CardWidth, tunables.CardHeight, CardDepth);
        var middle = hang.Point(placed.At, CardLift);
        var card = new PinBody { Pin = placed.Pin.Id, Position = middle, CollisionLayer = PhysicsLayers.Solid };
        card.AddChild(new CollisionShape3D { Shape = new BoxShape3D { Size = face } });
        card.AddChild(BoardBox.Of(face, Vector3.Zero, hang.Look.Card));
        var picture = placed.Pin.Words.StartsWith(PhotoHeading, System.StringComparison.Ordinal);
        var pictureHeight = picture ? tunables.CardHeight * PictureShare : 0;
        if (picture)
        {
            var inset = new Vector3(tunables.CardWidth - (2 * Gutter), pictureHeight, CardDepth);
            var down = (tunables.CardHeight / 2) - Gutter - (pictureHeight / 2);
            card.AddChild(BoardBox.Of(inset, new Vector3(0, down, WordsLift / 2), hang.Look.Picture));
        }

        var head = hang.Held == placed.Pin.Id ? hang.Look.Held : hang.Look.Pin;
        card.AddChild(BoardBox.Of(new Vector3(HeadSize, HeadSize, HeadSize), HeadAt(tunables), head));
        card.AddChild(Words(hang, placed.Pin.Words, pictureHeight));
        return card;
    }

    /// <summary>Where a card's pin head sits, relative to the card's middle.</summary>
    public static Vector3 HeadAt(BoardTunables tunables) =>
        new(0, (tunables.CardHeight / 2) - HeadDrop, HeadLift);

    private static Label3D Words(BoardHang hang, string words, float pictureHeight)
    {
        var tunables = hang.Tunables;
        var width = (tunables.CardWidth - (2 * Gutter)) / WordsPixel;
        var top = (tunables.CardHeight / 2) - Gutter - (pictureHeight > 0 ? pictureHeight + Gutter : HeadDrop);
        return new Label3D
        {
            Text = words,
            PixelSize = WordsPixel,
            FontSize = WordsFont,
            Modulate = Colors.Black,
            OutlineSize = 0,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            Width = width,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            Offset = new Vector2(-width / 2, 0),
            Position = new Vector3(0, top, WordsLift),
        };
    }
}
