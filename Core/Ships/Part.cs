using WriteOff.Core.Geometry;
using WriteOff.Core.Materials;

namespace WriteOff.Core.Ships;

/// <summary>One node of the structure graph: a frame, plate or component with its shape and materials.</summary>
public sealed record Part
{
    public required PartId Id { get; init; }

    public required PartKind Kind { get; init; }

    /// <summary>The part's shape in the ship's frame.</summary>
    public required Prism Shape { get; init; }

    /// <summary>What the part is made of. A compound part, such as a wall panel, lists several materials.</summary>
    public required IReadOnlyList<MaterialMass> Composition { get; init; }

    /// <summary>
    /// Slag the lance left on the part, in kg. It adds mass and counts against every material's purity.
    /// </summary>
    public double Slag { get; init; }

    /// <summary>The fluids the part holds until the drain kit empties it. Only a component holds any.</summary>
    public IReadOnlyList<FluidMass> Fluids { get; init; } = [];

    /// <summary>Mass in kg that belongs to no material stream: the slag, and any fluid not yet drained.</summary>
    public double Contamination => Slag + Fluids.Sum(entry => entry.Mass);

    /// <summary>The part's mass in kg: its materials, slag and fluids.</summary>
    public double Mass => Composition.Sum(entry => entry.Mass) + Contamination;
}
