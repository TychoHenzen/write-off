using WriteOff.Core.Materials;
using Xunit;

namespace WriteOff.UnitTests.Materials;

public sealed class GradeMultipliersTests
{
    private static readonly GradeMultipliers Multipliers = new() { A = 1, B = 0.6, C = 0.3 };

    [Theory]
    [InlineData(Grade.A, 1)]
    [InlineData(Grade.B, 0.6)]
    [InlineData(Grade.C, 0.3)]
    public static void Of_Grade_ItsOwnMultiplier(Grade grade, double expected) =>
        Assert.Equal(expected, Multipliers.Of(grade));

    [Fact]
    public static void Of_MixedScrap_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Multipliers.Of(Grade.MixedScrap));

    [Fact]
    public static void Problems_FallingMultipliers_None() => Assert.Empty(Multipliers.Problems());

    [Fact]
    public static void Problems_EqualMultipliers_None() =>
        Assert.Empty((Multipliers with { A = 0.3, B = 0.3 }).Problems());

    [Fact]
    public static void Problems_RisingAsTheGradeFalls_SaysSo() =>
        Assert.Equal(
            ["a, b and c must not rise as the grade falls, were 0.5, 0.6 and 0.3"],
            (Multipliers with { A = 0.5 }).Problems());

    [Fact]
    public static void Problems_NotAboveZero_NamesEach() =>
        Assert.Equal(
            ["a must be above 0, was 0", "b must be above 0, was 0", "c must be above 0, was 0"],
            (Multipliers with { A = 0, B = 0, C = 0 }).Problems());
}
