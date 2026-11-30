using System.Numerics;
using WriteOff.Core.Materials;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Ships;

/// <summary>One part as a ship file writes it: an axis-aligned box and what it is made of.</summary>
public sealed record PartDefinition
{
    public required string Id { get; init; }

    public required PartKind Kind { get; init; }

    /// <summary>The box's center, in metres in the ship's frame.</summary>
    public required Vector3 Center { get; init; }

    /// <summary>
    /// The box's full size along each axis, in metres. Neighbouring boxes touch; assembly opens the gaps.
    /// </summary>
    public required Vector3 Size { get; init; }

    public required IReadOnlyList<MaterialMass> Materials { get; init; }

    /// <summary>The fluids the part holds, which only a component may. Left out, it holds none.</summary>
    public IReadOnlyList<FluidMass> Fluids { get; init; } = [];

    internal IEnumerable<string> Problems()
    {
        var materials = Materials ?? [];
        var fluids = Fluids ?? [];
        var empty = materials.Count == 0 ? [$"{Id} has no materials"] : Array.Empty<string>();
        var held = fluids.Count > 0 && Kind != PartKind.Component
            ? [$"{Id} holds fluid, but only a component can"]
            : Array.Empty<string>();
        return TuningChecks.Positive($"{Id}.size", Size)
            .Concat(empty)
            .Concat(materials.SelectMany(entry => TuningChecks.Positive($"{Id}.{entry.Material}", entry.Mass)))
            .Concat(TuningChecks.Repeated(Id, materials.Select(entry => entry.Material)))
            .Concat(held)
            .Concat(fluids.SelectMany(entry => TuningChecks.Positive($"{Id}.{entry.Fluid}", entry.Mass)))
            .Concat(TuningChecks.Repeated(Id, fluids.Select(entry => entry.Fluid)));
    }
}
