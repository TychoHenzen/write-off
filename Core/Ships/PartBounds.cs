using System.Numerics;

namespace WriteOff.Core.Ships;

/// <summary>The shape dimensions written for a part in a ship definition.</summary>
public record PartBounds
{
    /// <summary>The box's center, in metres in the ship's frame. Defaults to the origin.</summary>
    public Vector3 Center { get; init; }

    /// <summary>
    /// The box's full size along each axis, in metres. Defaults to one metre per axis. Neighbouring boxes touch;
    /// assembly opens the gaps.
    /// </summary>
    public Vector3 Size { get; init; } = Vector3.One;

    /// <summary>
    /// The plate's own shape when it is not a box. Center and Size then hold its bounds. Left out, the part is the box.
    /// </summary>
    public SlabShape? Slab { get; init; }
}
