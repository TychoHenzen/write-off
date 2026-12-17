namespace WriteOff.Core.Ships;

/// <summary>
/// Parts that lost condition to hard knocks: the ship after them, and the parts that lost some, in id order.
/// </summary>
/// <remarks>A knock cuts no joint, so nothing splits off.</remarks>
public sealed record Knocked(StructureGraph Graph, IReadOnlyList<PartId> Parts) : ShipChange(Graph, null);
