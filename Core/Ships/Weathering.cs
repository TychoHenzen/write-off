using System.Numerics;
using WriteOff.Core.Geometry;

namespace WriteOff.Core.Ships;

/// <summary>
/// Where the years a ship spent adrift in the ring mark a part: only where its surface faces space. A point of the
/// surface faces space unless the point <see cref="Reach"/> out from it along the surface's outward normal lies in
/// one of the spaces the hull closes in that the part borders, its <see cref="Part.Indoors"/>.
/// </summary>
public static class Weathering
{
    /// <summary>How far out from a part's surface, in metres, lies the point that tells if it faces space.</summary>
    // ASSUMPTION: 3 cm, over the part clearance, which pulls each face of a part back from the room it bounds, and well
    // under the thickness of a plate, so a face never reaches through a wall into the room behind it.
    public const float Reach = 0.03f;

    /// <summary>The spaces of <paramref name="indoors"/> the box of <paramref name="part"/> borders.</summary>
    // A space within twice the reach of the box holds every point the reach finds from the part's surface, which
    // never stands out of that box, a slice of it included.
    // A slab is never a wall of a room: it is skin laid over the plating, so it faces space on both sides.
    internal static IReadOnlyList<Box> Bordered(IEnumerable<Box> indoors, PartDefinition part)
    {
        if (part.Slab is not null)
        {
            return [];
        }

        var near = new Box(part.Center, part.Size + new Vector3(4 * Reach));
        return [.. indoors.Where(near.Overlaps)];
    }
}
