using System.Numerics;

namespace WriteOff.Core.Geometry;

/// <summary>One triangle of a mesh, its corners in metres.</summary>
internal readonly record struct Triangle(Vector3 A, Vector3 B, Vector3 C)
{
    /// <summary>
    /// How far a ray from <paramref name="origin"/> along <paramref name="direction"/>, a unit vector, runs before it
    /// meets this triangle from either side, in metres, or null when it misses, runs parallel to it or points away.
    /// </summary>
    public float? Hit(Vector3 origin, Vector3 direction)
    {
        var edge = B - A;
        var other = C - A;
        var pivot = Vector3.Cross(direction, other);
        var det = Vector3.Dot(edge, pivot);
        if (MathF.Abs(det) < float.Epsilon)
        {
            return null;
        }

        var toOrigin = origin - A;
        var swing = Vector3.Cross(toOrigin, edge);
        var along = Vector3.Dot(other, swing) / det;
        var inside = Within(Vector3.Dot(toOrigin, pivot) / det, Vector3.Dot(direction, swing) / det);
        return inside && along > 0 ? along : null;
    }

    // The two barycentric coordinates of a point along the triangle's edges: inside means both are not behind a corner
    // and together do not pass the far edge.
    private static bool Within(float u, float v) => u >= 0 && v >= 0 && u + v <= 1;
}
