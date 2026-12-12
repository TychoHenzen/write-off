using System.Collections.Generic;
using System.Linq;
using Godot;

namespace WriteOff.Game.Ship;

/// <summary>
/// Icicles of frozen fluid that hang under the lump around a pipe's leak: each one tapers from a wide root to a point,
/// straight down from the lump's underside, and no two are the same length.
/// </summary>
internal static class LeakIcicles
{
    private const int Count = 10;
    private const int Salt = 23;

    // The icicles hang from this share of the lump's length either side of the leak, and within this many radians of
    // the lump's lowest line.
    private const float Reach = 0.65f;
    private const float Around = 0.6f;
    private const float Lowest = 3 * Mathf.Pi / 2;

    // An icicle's root sits this share of the pipe's radius inside the lump, so it grows out of it. Its width is the
    // narrowest share of the radius plus up to the spread, and its length the shortest share plus up to the spread.
    private const float Embed = 0.4f;
    private const float Narrowest = 0.3f;
    private const float WidthSpread = 0.25f;
    private const float Shortest = 2f;
    private const float LengthSpread = 4.5f;

    private static readonly HangingOutline Outline = new(
        [0, 0.2f, 0.45f, 0.7f, 0.88f, 1], [1, 0.8f, 0.55f, 0.32f, 0.14f, 0], Sides: 7);

    /// <summary>The rings of each icicle, root to tip, in the lump's colour.</summary>
    public static IEnumerable<IReadOnlyList<TubeRing>> Under(LeakLump lump) =>
        Enumerable.Range(0, Count).Select(index => Icicle(lump, index));

    private static List<TubeRing> Icicle(LeakLump lump, int index)
    {
        var line = lump.Line;
        var share = Reach * ((2 * (index + Share(lump, index, 0)) / Count) - 1);
        var spoke = line.Spoke(Lowest + (Around * ((2 * Share(lump, index, 1)) - 1)));
        var root = lump.Surface(share, spoke) + (Vector3.Up * (line.Radius * Embed));
        var length = line.Radius * (Shortest + (LengthSpread * Share(lump, index, 2)));
        var width = line.Radius * (Narrowest + (WidthSpread * Share(lump, index, 3)));
        return Outline.Rings(root, new HangingSize(length, width), lump.Colour);
    }

    private static float Share(LeakLump lump, int index, int draw) => lump.Line.Scatter.Share(index, Salt + draw);
}
