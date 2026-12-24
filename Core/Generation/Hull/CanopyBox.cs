using System.Numerics;

namespace WriteOff.Core.Generation.Hull;

/// <summary>
/// The block of a bridge's canopy, in metres: its sides at <c>Left</c> and <c>Right</c>, its sloped front rising from
/// <c>Front</c> over <c>Rake</c> metres of ship to its roof at <c>Top</c>, and its flat back at <c>Back</c>. It stands
/// from a <c>Floor</c> inside the hull's roof, and the band of windows runs up to <c>Sill</c>.
/// </summary>
internal readonly record struct CanopyBox(
    float Left, float Right, float Front, float Back, float Floor, float Sill, float Top, float Rake)
{
    /// <summary>Where the sloped front ends and the roof begins.</summary>
    public float Crest => Front + Rake;

    /// <summary>Where along the ship the sloped front stands at <paramref name="y"/>.</summary>
    public float SlopeAt(float y) => Front + (Rake * (y - Floor) / (Top - Floor));

    /// <summary>
    /// Every slab of the block, its id starting with <paramref name="prefix"/>, with the look of each. The windows are
    /// the lower slabs of the front and the sides, and the corners of each run counter-clockwise seen from outside.
    /// </summary>
    public IEnumerable<CanopySlab> Slabs(string prefix)
    {
        var low = SlopeAt(Sill);
        yield return new($"{prefix}-front-window", SkinParts.WindowLook, Across((Floor, Front), (Sill, low)));
        yield return new($"{prefix}-front-roof", "", Across((Sill, low), (Top, Crest)));
        yield return new($"{prefix}-top", "", Across((Top, Crest), (Top, Back)));
        yield return new($"{prefix}-back-low", "", Across((Floor, Back), (Sill, Back)));
        yield return new($"{prefix}-back-high", "", Across((Sill, Back), (Top, Back)));
        foreach (var (name, x) in new[] { ("left", Left), ("right", Right) })
        {
            yield return new($"{prefix}-{name}-window", SkinParts.WindowLook, Side(x, (Floor, Front), (Sill, low)));
            yield return new($"{prefix}-{name}-roof", "", Side(x, (Sill, low), (Top, Crest)));
        }
    }

    // A face across the whole block, between two lines at the given heights and places along the ship.
    private IReadOnlyList<Vector3> Across((float Y, float Z) from, (float Y, float Z) to) => Facing(
        [new(Left, from.Y, from.Z), new(Right, from.Y, from.Z), new(Right, to.Y, to.Z), new(Left, to.Y, to.Z)]);

    // A face in the plane of one side, between two lines whose fronts lie at the given places and whose backs lie at
    // the block's back.
    private IReadOnlyList<Vector3> Side(float x, (float Y, float Z) from, (float Y, float Z) to) => Facing(
        [new(x, from.Y, from.Z), new(x, from.Y, Back), new(x, to.Y, Back), new(x, to.Y, to.Z)]);

    private IReadOnlyList<Vector3> Facing(Vector3[] corners)
    {
        var inside = new Vector3((Left + Right) / 2, (Floor + Top) / 2, (Front + Back) / 2);
        var centre = corners.Aggregate(Vector3.Zero, (sum, corner) => sum + corner) / corners.Length;
        var normal = Vector3.Cross(corners[1] - corners[0], corners[2] - corners[1]);
        return Vector3.Dot(normal, centre - inside) < 0 ? [.. corners.Reverse()] : corners;
    }

    /// <summary>One slab of the block: its id, its look and its corners.</summary>
    public readonly record struct CanopySlab(string Id, string Look, IReadOnlyList<Vector3> Corners);
}
