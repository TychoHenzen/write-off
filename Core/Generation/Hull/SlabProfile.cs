using System.Numerics;

namespace WriteOff.Core.Generation.Hull;

/// <summary>
/// Halvorsen's hull: a box of flat steel slabs with a flat roof and flat sides, a small slanted slab along each roof
/// edge and a large one along each floor edge, so the section is a slab above a wide chine.
/// </summary>
internal sealed class SlabProfile(SkinTunables skin) : SkinProfile(skin)
{
    protected override IReadOnlyList<Vector2> Outline(Cross face)
    {
        var (middle, half) = (face.Across, face.Half + Skin.SideReach);
        var (roof, floor) = (Skin.Chamfer ?? 0, Skin.BottomChamfer ?? 0);

        // A slanted slab of leg c clears the plated corner it cuts across only when the floor lies at least c - reach
        // below the plating, so the chine hangs lower rather than cutting into the rooms.
        var (top, bottom) = (face.Top + Skin.Crown, face.Bottom - Skin.SideReach - Math.Max(0, floor - Skin.SideReach));
        return
        [
            new(middle + half - floor, bottom),
            new(middle + half, bottom + floor),
            new(middle + half, top - roof),
            new(middle + half - roof, top),
            new(middle - half + roof, top),
            new(middle - half, top - roof),
            new(middle - half, bottom + floor),
            new(middle - half + floor, bottom),
        ];
    }
}
