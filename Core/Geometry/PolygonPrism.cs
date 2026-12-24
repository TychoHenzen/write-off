using System.Numerics;

namespace WriteOff.Core.Geometry;

/// <summary>Builds the prism of a flat plate of any angle from the corners of its face.</summary>
public static class PolygonPrism
{
    /// <summary>
    /// The prism whose face is the polygon through <paramref name="corners"/>, <paramref name="thickness"/> metres
    /// thick and centered on that face. A face that is not quite flat is projected onto its average plane.
    /// </summary>
    /// <param name="corners">The face's corners in order, counter-clockwise seen from outside.</param>
    /// <param name="thickness">The extent along the face's normal, in metres.</param>
    /// <exception cref="ArgumentException">The corners do not make a convex face with a direction.</exception>
    public static Prism Of(IReadOnlyList<Vector3> corners, float thickness)
    {
        var normal = Normal(corners);
        if (normal == Vector3.Zero)
        {
            throw new ArgumentException("A plate's corners need to span a face.");
        }

        var centre = corners.Aggregate(Vector3.Zero, (sum, corner) => sum + corner) / corners.Count;
        var u = Vector3.Normalize(corners[1] - corners[0] - (normal * Vector3.Dot(corners[1] - corners[0], normal)));
        var v = Vector3.Cross(normal, u);
        return new Prism
        {
            Origin = centre,
            U = u,
            V = v,
            Outline = new ConvexOutline([.. corners.Select(corner => Flatten(corner - centre, u, v))]),
            Thickness = thickness,
        };
    }

    // Newell's method: the sum of the edges' cross products points along the face's normal and is not thrown off by
    // corners that do not lie in one plane.
    private static Vector3 Normal(IReadOnlyList<Vector3> corners)
    {
        var sum = Vector3.Zero;
        for (var at = 0; at < corners.Count; at++)
        {
            sum += Vector3.Cross(corners[at] - corners[0], corners[(at + 1) % corners.Count] - corners[0]);
        }

        return sum.LengthSquared() < float.Epsilon ? Vector3.Zero : Vector3.Normalize(sum);
    }

    private static Vector2 Flatten(Vector3 offset, Vector3 u, Vector3 v) =>
        new(Vector3.Dot(offset, u), Vector3.Dot(offset, v));
}
