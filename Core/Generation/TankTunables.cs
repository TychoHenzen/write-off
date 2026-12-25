using WriteOff.Core.Materials;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Generation;

/// <summary>One saddle tank on a tank module's hull: a cylinder along the ship, sunk a little into the skin.</summary>
public sealed record TankTunables
{
    /// <summary>How wide the cylinder is, from its axis to its wall, in metres.</summary>
    public required float Radius { get; init; }

    /// <summary>How much of the module's length the cylinder takes, above 0 and up to 1.</summary>
    public required float LengthShare { get; init; }

    /// <summary>How far the cylinder sinks into the skin, in metres, so that no gap shows.</summary>
    public required float Sink { get; init; }

    public required IReadOnlyList<MaterialMass> Materials { get; init; }

    public required IReadOnlyList<FluidMass> Fluids { get; init; }

    internal IEnumerable<string> Problems(string name) =>
        TuningChecks.Positive($"{name}.radius", Radius)
            .Concat(TuningChecks.Positive($"{name}.length_share", LengthShare))
            .Concat(LengthShare <= 1 ? [] : [$"{name}.length_share must be at most 1"])
            .Concat(TuningChecks.Positive($"{name}.sink", Sink))
            .Concat(MaterialChecks.Of(name, Materials));
}
