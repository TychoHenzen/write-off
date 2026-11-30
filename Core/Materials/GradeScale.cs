using WriteOff.Core.Tuning;

namespace WriteOff.Core.Materials;

/// <summary>The lowest purity each grade accepts, from 0 to 1, read from <c>Data/sorting.json</c>.</summary>
public sealed record GradeScale : ITunables
{
    public required double A { get; init; }

    public required double B { get; init; }

    public required double C { get; init; }

    /// <summary>The best grade whose lowest purity <paramref name="purity"/> reaches.</summary>
    public Grade GradeOf(double purity) =>
        purity >= A ? Grade.A : purity >= B ? Grade.B : purity >= C ? Grade.C : Grade.MixedScrap;

    public IEnumerable<string> Problems() =>
        TuningChecks.Positive("c", C)
            .Concat(Below(("b", B), ("a", A)))
            .Concat(Below(("c", C), ("b", B)))
            .Concat(AtMostOne());

    private static IEnumerable<string> Below((string Name, double Value) lower, (string Name, double Value) higher) =>
        lower.Value < higher.Value
            ? []
            : [FormattableString.Invariant($"{lower.Name} must be below {higher.Name}, was {lower.Value}")];

    private IEnumerable<string> AtMostOne() =>
        A <= 1 ? [] : [FormattableString.Invariant($"a must be at most 1, was {A}")];
}
