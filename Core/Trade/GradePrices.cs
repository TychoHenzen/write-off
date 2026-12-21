using WriteOff.Core.Materials;
namespace WriteOff.Core.Trade;
/// <summary>What each grade of a material stream pays, as a share of the grade A price.</summary>
public sealed record GradePrices
{
    public required double A { get; init; }
    public required double B { get; init; }
    public required double C { get; init; }

    /// <summary>The share of the grade A price that <paramref name="grade"/> pays. No grade pays all.</summary>
    public double Of(Grade? grade) =>
        grade switch
        {
            Grade.A => A,
            Grade.B => B,
            Grade.C => C,
            _ => 1,
        };
}
