using WriteOff.Core.Materials;

namespace WriteOff.Core.Ships;

/// <summary>A part emptied by the drain kit: the ship after it, the part, and the fluids pumped out of it.</summary>
/// <remarks>Draining cuts no joint, so nothing splits off.</remarks>
public sealed record Drained(StructureGraph Graph, PartId Part, IReadOnlyList<FluidMass> Fluids)
    : ShipChange(Graph, null);
