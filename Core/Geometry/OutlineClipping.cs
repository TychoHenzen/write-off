using System.Numerics;

namespace WriteOff.Core.Geometry;

/// <summary>Cuts a convex outline along a straight line. What is left on either side stays convex.</summary>
public static class OutlineClipping
{
    // A corner this close to the line, in metres, counts as on it, so a cut through a corner leaves no sliver edge.
    private const float OnTheLine = 1e-5f;

    /// <summary>
    /// The part of <paramref name="outline"/> inside <paramref name="half"/>, or null when no corner lies inside it.
    /// A corner on the line belongs to both sides.
    /// </summary>
    public static ConvexOutline? Keep(ConvexOutline outline, HalfPlane half)
    {
        var corners = outline.Corners;
        if (!corners.Any(corner => Depth(half, corner) > 0))
        {
            return null;
        }

        var kept = new List<Vector2>();
        for (var index = 0; index < corners.Count; index++)
        {
            var start = corners[index];
            var end = corners[(index + 1) % corners.Count];
            var (from, to) = (Depth(half, start), Depth(half, end));
            if (from >= 0)
            {
                kept.Add(start);
            }

            if (from * to < 0)
            {
                kept.Add(Vector2.Lerp(start, end, from / (from - to)));
            }
        }

        return new ConvexOutline(kept);
    }

    private static float Depth(HalfPlane half, Vector2 point)
    {
        var depth = half.Depth(point);
        return MathF.Abs(depth) <= OnTheLine ? 0 : depth;
    }
}
