using WriteOff.Core.Materials;
using Xunit;

namespace WriteOff.UnitTests.Materials;

public sealed class GradeScaleTests
{
    private static readonly GradeScale Scale = new() { A = 0.98, B = 0.9, C = 0.75 };

    [Theory]
    [InlineData(1, Grade.A)]
    [InlineData(0.98, Grade.A)]
    [InlineData(0.979, Grade.B)]
    [InlineData(0.9, Grade.B)]
    [InlineData(0.899, Grade.C)]
    [InlineData(0.75, Grade.C)]
    [InlineData(0.749, Grade.MixedScrap)]
    [InlineData(0, Grade.MixedScrap)]
    public static void GradeOf_Purity_LowestThresholdItReaches(double purity, Grade expected) =>
        Assert.Equal(expected, Scale.GradeOf(purity));

    [Fact]
    public static void Problems_DescendingScale_None() => Assert.Empty(Scale.Problems());

    [Fact]
    public static void Problems_OutOfOrder_NamesEachPair() =>
        Assert.Equal(
            ["b must be below a, was 0.99", "c must be below b, was 0.995"],
            (Scale with { B = 0.99, C = 0.995 }).Problems());

    [Fact]
    public static void Problems_AAboveOneAndCZero_NamesBoth() =>
        Assert.Equal(
            ["c must be above 0, was 0", "a must be at most 1, was 1.5"],
            (Scale with { A = 1.5, C = 0 }).Problems());
}
