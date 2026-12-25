using System.Numerics;

namespace WriteOff.Core.Story;

/// <summary>A rectangle across the ring's plane, in metres from the ring's origin (x, then z).</summary>
public readonly record struct MapRegion(Vector2 Low, Vector2 High)
{
    /// <summary>The four corners, going round.</summary>
    public IReadOnlyList<Vector2> Corners =>
        [Low, new Vector2(High.X, Low.Y), High, new Vector2(Low.X, High.Y)];
}
