using WriteOff.Core.Geometry;

namespace WriteOff.Core.Ships;

/// <summary>
/// A joint cut out of the ship: the ship after the cut, the joint, and the split, if that was the last joint between
/// its two parts.
/// </summary>
public sealed record Severance(StructureGraph Graph, Joint Severed)
    : ShipChange(Graph, PieceSplit.Between(Graph, Severed.A, Severed.B))
{
    /// <summary>The parts the joint held that still had fuel in them, which the fire burns up.</summary>
    public required IReadOnlyList<PartId> Burned { get; init; }

    /// <summary>
    /// The spaces the cut let out, as boxes in the ship's frame: those still holding their air that a part the joint
    /// held bordered.
    /// </summary>
    public required IReadOnlyList<Box> BlownSpaces { get; init; }

    /// <summary>
    /// The powered parts that hold electronics, which the cut freed and which surged for it. Each lost condition, as
    /// the cut's surge says.
    /// </summary>
    public IReadOnlyList<PartId> Surged { get; init; } = [];

    /// <summary>Whether the cut was live: a part the joint held still had fuel in it, so it ignites.</summary>
    public bool Ignited => Burned.Count > 0;

    /// <summary>Whether the cut let a room out.</summary>
    public bool BlewOut => BlownSpaces.Count > 0;
}
