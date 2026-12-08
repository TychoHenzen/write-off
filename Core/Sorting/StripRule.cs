using WriteOff.Core.Ships;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Sorting;

/// <summary>
/// How long the strip bench works on a part, which is the setup time and then the part's mass over the rate, and how
/// big the blocks are that it leaves.
/// </summary>
public sealed record StripRule
{
    /// <summary>How long setting a part up on the bench takes, in seconds.</summary>
    public required float Setup { get; init; }

    /// <summary>How fast the bench takes a part apart, in kg per second.</summary>
    public required float Rate { get; init; }

    /// <summary>How tightly the bench packs a component, in kg per cubic metre.</summary>
    public required float ComponentDensity { get; init; }

    /// <summary>The shortest edge a component's block gets, in metres, so a light one can still be aimed at.</summary>
    public required float ComponentMinSide { get; init; }

    /// <summary>The space the bench leaves between two components, in metres.</summary>
    public required float ComponentGap { get; init; }

    /// <summary>How long stripping <paramref name="piece"/> takes, in seconds.</summary>
    public float Seconds(Piece piece) => Setup + (float)(piece.Mass / Rate);

    /// <summary>The edge of the cube that holds <paramref name="mass"/> kg of component, in metres.</summary>
    // ASSUMPTION: the design gives a component no size, so it is a cube packed at one density for every material,
    // small beside the part it came out of and still large enough to aim at.
    internal float Side(double mass) => MathF.Max(ComponentMinSide, MathF.Cbrt((float)mass / ComponentDensity));

    internal IEnumerable<string> Problems() =>
        TuningChecks.Positive("strip_bench.setup", Setup)
            .Concat(TuningChecks.Positive("strip_bench.rate", Rate))
            .Concat(TuningChecks.Positive("strip_bench.component_density", ComponentDensity))
            .Concat(TuningChecks.Positive("strip_bench.component_min_side", ComponentMinSide))
            .Concat(TuningChecks.Positive("strip_bench.component_gap", ComponentGap));
}
