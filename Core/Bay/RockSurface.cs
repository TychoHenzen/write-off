using System.Numerics;
using WriteOff.Core.Geometry;

namespace WriteOff.Core.Bay;

/// <summary>
/// The surface of a <see cref="RockBall"/>, laid out once so that rays can be cast against it. Where the bay's rock is
/// belongs to the crater's data, so a node that needs a gap to the rock asks here instead of waiting on the engine to
/// build the rock's collision.
/// </summary>
public sealed class RockSurface
{
    private const int CornersPerTriangle = 3;

    private readonly IReadOnlyList<Triangle> _triangles;

    public RockSurface(RockBall ball)
    {
        var mesh = ball.Mesh();
        _triangles = mesh.Triangles
            .Chunk(CornersPerTriangle)
            .Select(corners => new Triangle(
                mesh.Vertices[corners[0]], mesh.Vertices[corners[1]], mesh.Vertices[corners[2]]))
            .ToList();
    }

    /// <summary>
    /// How far a ray from <paramref name="from"/> along <paramref name="direction"/>, a unit vector, runs before it
    /// meets the surface, in metres, or null when it never does. The surface counts from either side, so the nearest
    /// one wins whether the ray starts inside the ball or outside it.
    /// </summary>
    public float? Reach(Vector3 from, Vector3 direction) =>
        _triangles.Select(triangle => triangle.Hit(from, direction)).Min();
}
