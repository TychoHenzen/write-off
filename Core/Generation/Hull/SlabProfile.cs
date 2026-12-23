using System.Numerics;

namespace WriteOff.Core.Generation.Hull;

/// <summary>Halvorsen's hull: a box of flat steel slabs with its four long corners cut off by slanted ones.</summary>
internal sealed class SlabProfile(SkinTunables skin) : SkinProfile(skin)
{
    protected override IReadOnlyList<Vector2> Outline(Cross face)
    {
        var (middle, half) = (face.Across, face.Half + Skin.SideReach);
        var (top, bottom) = (face.Top + Skin.Crown, face.Bottom - Skin.SideReach);
        var cut = Skin.Chamfer ?? 0;
        return
        [
            new(middle + half - cut, bottom),
            new(middle + half, bottom + cut),
            new(middle + half, top - cut),
            new(middle + half - cut, top),
            new(middle - half + cut, top),
            new(middle - half, top - cut),
            new(middle - half, bottom + cut),
            new(middle - half + cut, bottom),
        ];
    }
}
