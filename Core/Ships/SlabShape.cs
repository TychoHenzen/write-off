using System.Numerics;
using WriteOff.Core.Geometry;

namespace WriteOff.Core.Ships;

/// <summary>
/// A part that is a flat plate of any angle, not a box: the corners of its face and how thick it is. A part that has
/// one keeps its box as the bounds of the plate.
/// </summary>
public sealed record SlabShape
{
    /// <summary>The face's corners in the ship's frame in metres, counter-clockwise seen from outside.</summary>
    public required IReadOnlyList<Vector3> Corners { get; init; }

    /// <summary>The extent along the face's normal, in metres.</summary>
    public required float Thickness { get; init; }

    /// <summary>The prism of the plate, pulled in by <paramref name="clearance"/> metres of thickness.</summary>
    public Prism ToPrism(float clearance) => PolygonPrism.Of(Corners, Thickness - clearance);

    /// <summary>The smallest box that holds the plate.</summary>
    public Box Bounds() => PolygonPrism.Of(Corners, Thickness).Bounds();

    internal IEnumerable<string> Problems(string id)
    {
        if (Corners.Count < 3)
        {
            return [$"{id}.slab needs three or more corners"];
        }

        return Thickness > 0 ? [] : [$"{id}.slab.thickness must be above 0"];
    }
}
