using WriteOff.Core.Materials;
using WriteOff.Core.Readouts;
using WriteOff.Core.Sorting;
using Xunit;

namespace WriteOff.UnitTests.Readouts;

public sealed class WordingTests
{
    [Fact]
    public static void Words_TwoWordEnum_LowerCaseWords() =>
        Assert.Equal("parts rack", Wording.Words(DropKind.PartsRack));

    [Fact]
    public static void Capitalised_LowerCaseWords_FirstLetterUp() =>
        Assert.Equal("Mixed chute", Wording.Capitalised("mixed chute"));

    [Theory]
    [InlineData(1, "1 piece")]
    [InlineData(0, "0 pieces")]
    [InlineData(3, "3 pieces")]
    public static void Counted_OneOrMore_PluralUnlessOne(int count, string expected) =>
        Assert.Equal(expected, Wording.Counted(count, "piece"));

    [Theory]
    [InlineData(Grade.B, "grade B")]
    [InlineData(Grade.MixedScrap, "mixed scrap")]
    public static void Of_Grade_WhatItPaysAs(Grade grade, string expected) => Assert.Equal(expected, Wording.Of(grade));

    [Fact]
    public static void Invariant_Fraction_PointNotComma() => Assert.Equal("0.5 kg", Wording.Invariant($"{0.5} kg"));
}
