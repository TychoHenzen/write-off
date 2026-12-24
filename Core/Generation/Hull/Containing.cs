using System.Numerics;

namespace WriteOff.Core.Generation.Hull;

/// <summary>Grows a section outline until it holds the face of the plating it wraps, corners and all.</summary>
internal static class Containing
{
    // ASSUMPTION: a skin that has to grow stands off the plating by this share of its size, so that no corner of the
    // plating touches a slab, because a slab and a plate that touch would catch on one another when one comes loose.
    private const float Standoff = 1.02f;

    public static IReadOnlyList<Vector2> Scale(IReadOnlyList<Vector2> ring, Cross face)
    {
        var needed = Enumerable.Range(0, ring.Count).SelectMany(at => Needs(ring, at, face)).Max();
        var factor = Math.Max(1f, needed * Standoff);
        return [.. ring.Select(corner => face.Centre + ((corner - face.Centre) * factor))];
    }

    // The growth at which this edge reaches each corner of the face: the corner's depth behind the edge, over the
    // edge's own depth from the centre.
    private static IEnumerable<float> Needs(IReadOnlyList<Vector2> ring, int at, Cross face)
    {
        var (from, to) = (ring[at], ring[(at + 1) % ring.Count]);
        var outward = Vector2.Normalize(new Vector2(to.Y - from.Y, from.X - to.X));
        var held = Vector2.Dot(outward, from - face.Centre);
        return face.Corners.Select(corner => Vector2.Dot(outward, corner - face.Centre) / held);
    }
}
