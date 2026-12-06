using System.Numerics;
using WriteOff.Core.Materials;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Generation;

/// <summary>The box of one breaker or valve.</summary>
public sealed record FittingTunables
{
    /// <summary>Its full size along each axis, in metres.</summary>
    public required Vector3 Size { get; init; }

    public required IReadOnlyList<MaterialMass> Materials { get; init; }

    internal IEnumerable<string> Problems(string name) =>
        TuningChecks.Positive($"{name}.size", Size).Concat(MaterialChecks.Of(name, Materials));
}
