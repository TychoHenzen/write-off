namespace WriteOff.Core.Ships;

/// <summary>A ship computer that a power cell was plugged into: the ship after it, and the computer.</summary>
/// <remarks>Nothing splits off, and no joint changes.</remarks>
public sealed record Plugged(StructureGraph Graph, PartId Computer) : ShipChange(Graph, null);
