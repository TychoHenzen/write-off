using System.Numerics;

namespace WriteOff.Core.Geometry;

/// <summary>
/// A convex polygon in a part's own plane, in metres. Corners run counter-clockwise, so every edge has the inside on
/// its left. A slice along a straight line leaves two convex outlines, which is why parts keep this shape.
/// </summary>
public sealed class ConvexOutline
{
    private const int MinCorners = 3;

    /// <exception cref="ArgumentException">Fewer than three corners, or the corners do not turn left.</exception>
    public ConvexOutline(IReadOnlyList<Vector2> corners)
    {
        if (corners.Count < MinCorners || !Enumerable.Range(0, corners.Count).All(index => TurnsLeft(corners, index)))
        {
            throw new ArgumentException("An outline needs three or more corners in counter-clockwise order.");
        }

        Corners = corners;
        Area = Edges(corners).Sum(edge => (double)Cross(edge.Start, edge.End)) / 2;
        Perimeter = Edges(corners).Sum(edge => Vector2.Distance(edge.Start, edge.End));
        Centroid = WeightedCenter(corners, Area);
    }

    public IReadOnlyList<Vector2> Corners { get; }

    /// <summary>The enclosed area, in square metres.</summary>
    public double Area { get; }

    /// <summary>The length of the edges, in metres.</summary>
    public float Perimeter { get; }

    public Vector2 Centroid { get; }

    /// <summary>A rectangle of the given width and height, centered on the origin.</summary>
    public static ConvexOutline Rectangle(Vector2 size)
    {
        var half = size / 2;
        return new ConvexOutline([-half, new Vector2(half.X, -half.Y), half, new Vector2(-half.X, half.Y)]);
    }

    /// <summary>
    /// How far <paramref name="point"/> lies outside the outline, or 0 when it is inside or on an edge.
    /// </summary>
    public float DistanceTo(Vector2 point)
    {
        var edges = Edges(Corners).ToList();
        return edges.All(edge => Cross(edge.End - edge.Start, point - edge.Start) >= 0)
            ? 0
            : edges.Min(edge => DistanceToEdge(edge, point));
    }

    private static IEnumerable<Edge> Edges(IReadOnlyList<Vector2> corners) =>
        corners.Select((corner, index) => new Edge(corner, corners[(index + 1) % corners.Count]));

    private static bool TurnsLeft(IReadOnlyList<Vector2> corners, int index)
    {
        var corner = corners[(index + 1) % corners.Count];
        var after = corners[(index + 2) % corners.Count];
        return Cross(corner - corners[index], after - corner) > 0;
    }

    private static Vector2 WeightedCenter(IReadOnlyList<Vector2> corners, double area)
    {
        var sum = Edges(corners).Aggregate(Vector2.Zero, (total, edge) =>
            total + ((edge.Start + edge.End) * Cross(edge.Start, edge.End)));
        return sum / (float)(6 * area);
    }

    private static float DistanceToEdge(Edge edge, Vector2 point)
    {
        var along = edge.End - edge.Start;
        var t = Math.Clamp(Vector2.Dot(point - edge.Start, along) / along.LengthSquared(), 0, 1);
        return Vector2.Distance(point, edge.Start + (along * t));
    }

    private static float Cross(Vector2 a, Vector2 b) => (a.X * b.Y) - (a.Y * b.X);

    private readonly record struct Edge(Vector2 Start, Vector2 End);
}
