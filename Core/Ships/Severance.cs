namespace WriteOff.Core.Ships;

/// <summary>
/// A joint cut out of the ship: the ship after the cut, the joint, and the split, if that was the last joint between
/// its two parts.
/// </summary>
public sealed record Severance(StructureGraph Graph, Joint Severed)
    : ShipChange(Graph, PieceSplit.Between(Graph, Severed.A, Severed.B))
{
    /// <summary>Whether the cut was live: a part the joint held still had fuel in it, so it ignites.</summary>
    public required bool Ignited { get; init; }

    /// <summary>Whether the cut let a room out: a part the joint held bordered a space still holding its air.</summary>
    public required bool BlewOut { get; init; }
}
