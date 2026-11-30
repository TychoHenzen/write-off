namespace WriteOff.Core.Ships;

/// <summary>
/// A joint cut out of the ship: the ship after the cut, the joint, and the split, if that was the last joint between
/// its two parts.
/// </summary>
public sealed record Severance(StructureGraph Graph, Joint Severed)
    : ShipChange(Graph, PieceSplit.Between(Graph, Severed.A, Severed.B));
