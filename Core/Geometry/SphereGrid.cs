using System.Numerics;

namespace WriteOff.Core.Geometry;

/// <summary>
/// Builds a closed mesh over a ball-shaped surface: a point at each pole, with rings of points between them.
/// </summary>
public static class SphereGrid
{
    /// <summary>
    /// The mesh over <paramref name="surface"/>. It is closed: every edge joins exactly two triangles.
    /// </summary>
    /// <param name="rings">The number of rings of points between the poles, at least 1.</param>
    /// <param name="segments">The number of points around each ring, at least 3.</param>
    /// <param name="surface">Maps a unit direction from the ball's centre to the surface's point that way.</param>
    public static IndexedMesh Build(int rings, int segments, Func<Vector3, Vector3> surface)
    {
        var vertices = Directions(rings, segments).Select(surface).ToList();
        var triangles = Enumerable.Range(0, segments).SelectMany(segment => Column(rings, segments, segment));
        return new IndexedMesh(vertices, triangles.ToList());
    }

    // The north pole first, then each ring from north to south, then the south pole.
    private static IEnumerable<Vector3> Directions(int rings, int segments)
    {
        yield return Vector3.UnitY;
        for (var ring = 0; ring < rings; ring++)
        {
            var polar = MathF.PI * (ring + 1) / (rings + 1);
            for (var segment = 0; segment < segments; segment++)
            {
                var azimuth = MathF.Tau * segment / segments;
                var across = MathF.Sin(polar);
                yield return new Vector3(across * MathF.Cos(azimuth), MathF.Cos(polar), across * MathF.Sin(azimuth));
            }
        }

        yield return -Vector3.UnitY;
    }

    // The triangles between one segment and the next, from the north pole down to the south pole.
    private static IEnumerable<int> Column(int rings, int segments, int segment)
    {
        var next = (segment + 1) % segments;
        int At(int ring, int around) => 1 + (ring * segments) + around;
        int[] north = [0, At(0, segment), At(0, next)];
        int[] south = [At(rings - 1, segment), 1 + (rings * segments), At(rings - 1, next)];
        var quads = Enumerable.Range(0, rings - 1).SelectMany(ring => new[]
        {
            At(ring, segment), At(ring + 1, segment), At(ring, next),
            At(ring, next), At(ring + 1, segment), At(ring + 1, next),
        });
        return north.Concat(quads).Concat(south);
    }
}
