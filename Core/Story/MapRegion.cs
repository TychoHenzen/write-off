using System.Numerics;

namespace WriteOff.Core.Story;

/// <summary>A closed band outline across the ring's plane, in metres from its origin (x, then z).</summary>
public readonly record struct MapRegion(Vector2 Low, Vector2 High, IReadOnlyList<Vector2>? Boundary = null)
{
    /// <summary>The boundary points, going round.</summary>
    public IReadOnlyList<Vector2> Corners => Boundary ??
    [
        Low,
        new Vector2(High.X, Low.Y),
        High,
        new Vector2(Low.X, High.Y)
    ];

    /// <summary>A region with a sampled outline.</summary>
    public static MapRegion Polygon(IReadOnlyList<Vector2> points) =>
        new(points.Aggregate(Vector2.Min), points.Aggregate(Vector2.Max), points);
}
