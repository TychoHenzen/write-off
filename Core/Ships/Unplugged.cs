namespace WriteOff.Core.Ships;

/// <summary>A ship computer whose power cell was unplugged: the ship after it, and the computer.</summary>
public sealed record Unplugged(StructureGraph Graph, PartId Computer) : PowerChange(Graph, Computer);
