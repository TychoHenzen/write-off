namespace WriteOff.Core.Ships;

/// <summary>A ship computer that a power cell was plugged into: the ship after it, and the computer.</summary>
public sealed record Plugged(StructureGraph Graph, PartId Computer) : PowerChange(Graph, Computer);
