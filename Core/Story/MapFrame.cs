using System.Numerics;

namespace WriteOff.Core.Story;

/// <summary>
/// How the ring map's points land on a panel: one scale on both axes, so the ring is not stretched, and an offset
/// that centres what the map shows. Every point it was fitted to lands inside the panel.
/// </summary>
/// <param name="Offset">Where the ring's origin lands on the panel, in pixels from its top left corner.</param>
/// <param name="Scale">Pixels per metre.</param>
public readonly record struct MapFrame(Vector2 Offset, float Scale)
{
    /// <summary>
    /// The frame that fits all of <paramref name="points"/> into a panel <paramref name="room"/> pixels across. A panel
    /// with no room, as one has before it is laid out, gets a scale of nearly nothing and never a negative one.
    /// </summary>
    public static MapFrame Fit(IReadOnlyCollection<Vector2> points, Vector2 room)
    {
        var low = points.Aggregate(Vector2.Min);
        var high = points.Aggregate(Vector2.Max);
        var span = Vector2.Max(high - low, Vector2.One);
        var space = Vector2.Max(room, Vector2.One);
        var scale = Math.Min(space.X / span.X, space.Y / span.Y);
        return new MapFrame(((space - (span * scale)) / 2) - (low * scale), scale);
    }

    /// <summary>Where <paramref name="at"/>, in metres from the ring's origin, lands on the panel.</summary>
    public Vector2 ToPanel(Vector2 at) => Offset + (at * Scale);

    /// <summary>The world position under <paramref name="on"/> pixels from the panel's top left corner.</summary>
    public Vector2 FromPanel(Vector2 on) => (on - Offset) / Scale;

    /// <summary>A frame moved by <paramref name="pixels"/> while keeping its scale.</summary>
    public MapFrame Pan(Vector2 pixels) => this with { Offset = Offset + pixels };

    /// <summary>A frame zoomed by <paramref name="factor"/> around <paramref name="cursor"/>.</summary>
    public MapFrame Zoom(Vector2 cursor, float factor)
    {
        var scale = Math.Max(float.Epsilon, Scale * factor);
        var offset = cursor - (FromPanel(cursor) * scale);
        return new MapFrame(offset, scale);
    }
}
