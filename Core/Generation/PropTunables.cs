using System.Numerics;
using WriteOff.Core.Materials;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Generation;

/// <summary>One thing a module holds, such as a bunk or a reactor core, which the tools work like any part.</summary>
public sealed record PropTunables
{
    /// <summary>The name of how it is drawn, such as <c>bunk</c>.</summary>
    public required string Look { get; init; }

    public required PropMount Mount { get; init; }

    /// <summary>Its middle, in metres to starboard of the ship's middle line.</summary>
    public required float X { get; init; }

    /// <summary>
    /// How far along the module its middle stands, from 0 at the front wall to 1 at the rear one. A stern mount
    /// ignores it.
    /// </summary>
    public float Along { get; init; }

    /// <summary>Its full size along each axis, in metres.</summary>
    public required Vector3 Size { get; init; }

    public required IReadOnlyList<MaterialMass> Materials { get; init; }

    public IReadOnlyList<FluidMass> Fluids { get; init; } = [];

    internal IEnumerable<string> Problems(string name) =>
        TuningChecks.Positive($"{name}.size", Size)
            .Concat(Look.Length == 0 ? [$"{name}.look is empty"] : [])
            .Concat(Along is < 0 or > 1 ? [$"{name}.along must be from 0 to 1"] : [])
            .Concat(MaterialChecks.Of(name, Materials));
}
