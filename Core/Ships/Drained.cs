using WriteOff.Core.Materials;

namespace WriteOff.Core.Ships;

/// <summary>
/// A part emptied by the drain kit, together with its line: the ship after it, the part the kit was on, and the fluids
/// pumped out of the whole line.
/// </summary>
/// <remarks>Draining cuts no joint, so nothing splits off.</remarks>
public sealed record Drained(StructureGraph Graph, PartId Part, IReadOnlyList<FluidMass> Fluids)
    : ShipChange(Graph, null);
