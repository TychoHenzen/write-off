namespace WriteOff.Core.Ships;

/// <summary>A data core whose records were read: the ship after it, and the core.</summary>
/// <remarks>Nothing splits off, and no joint changes.</remarks>
public sealed record CoreRead(StructureGraph Graph, PartId Core) : ShipChange(Graph, null);
