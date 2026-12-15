using WriteOff.Core.Materials;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Generation;

/// <summary>The size and place of one network's cable or pipe.</summary>
public sealed record LineTunables
{
    /// <summary>The width and height of its square cross-section, in metres.</summary>
    public required float Size { get; init; }

    /// <summary>
    /// Where a pipe under the deck runs, in metres to starboard of the middle line. A cable along a wall takes only
    /// the side from its sign.
    /// </summary>
    public required float Offset { get; init; }

    /// <summary>How high above the deck a cable along a wall runs, in metres. A pipe under it ignores this.</summary>
    public required float Height { get; init; }

    /// <summary>What one metre of it is made of.</summary>
    public required IReadOnlyList<MaterialMass> MaterialsPerMetre { get; init; }

    /// <summary>What one metre of it holds. Left out, it holds no fluid.</summary>
    // ASSUMPTION: Data/generator.json puts 2 kg in a metre of fuel pipe, because nothing yet says how much a fuel
    // line holds.
    public IReadOnlyList<FluidMass> FluidsPerMetre { get; init; } = [];

    internal IEnumerable<string> Problems(string name) =>
        TuningChecks.Positive($"{name}.size", Size)
            .Concat(MaterialChecks.Of(name, MaterialsPerMetre));
}
