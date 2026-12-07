using WriteOff.Core.Materials;

namespace WriteOff.Core.Ships;

/// <summary>
/// A part the strip bench took apart: the ship after it, without the part, and the materials it gave, in id order.
/// </summary>
/// <remarks>The part was a piece on its own, so nothing splits off.</remarks>
public sealed record Stripped(StructureGraph Graph, PartId Part, IReadOnlyList<MaterialMass> Materials)
    : ShipChange(Graph, null)
{
    /// <summary>The loose components in the ship in the part's place.</summary>
    public IReadOnlyList<PartId> Components { get; init; } = [];
}
