namespace WriteOff.Core.Ships;

/// <summary>A ship computer whose power changed: the ship after it, and the computer.</summary>
/// <remarks>Nothing splits off, and no joint changes.</remarks>
public abstract record PowerChange(StructureGraph Graph, PartId Computer) : ShipChange(Graph, null);
