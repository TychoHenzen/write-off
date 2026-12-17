using WriteOff.Core.Tuning;

namespace WriteOff.Core.Materials;

/// <summary>What each grade multiplies its material's price by, read from <c>Data/prices.json</c>.</summary>
public sealed record GradeMultipliers : ITunables
{
    public required double A { get; init; }

    public required double B { get; init; }

    public required double C { get; init; }

    /// <summary>What <paramref name="grade"/>, which is one of A, B and C, multiplies the price by.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The grade is mixed scrap, which has its own price.</exception>
    public double Of(Grade grade) => grade switch
    {
        Grade.A => A,
        Grade.B => B,
        Grade.C => C,
        _ => throw new ArgumentOutOfRangeException(nameof(grade), grade, "Mixed scrap pays a price of its own."),
    };

    public IEnumerable<string> Problems() =>
        TuningChecks.Positive("a", A)
            .Concat(TuningChecks.Positive("b", B))
            .Concat(TuningChecks.Positive("c", C))
            .Concat(Falling());

    private IEnumerable<string> Falling() =>
        B <= A && C <= B
            ? []
            : [FormattableString.Invariant($"a, b and c must not rise as the grade falls, were {A}, {B} and {C}")];
}
