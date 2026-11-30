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

    /// <summary>The part's mass in kg: its materials and its slag.</summary>
    public double Mass => Composition.Sum(entry => entry.Mass) + Slag;
}
