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

    [Theory]
    [InlineData(1200, "Worth 1,200 credits")]
    [InlineData(864, "Worth 864 credits")]
    [InlineData(1234567, "Worth 1,234,567 credits")]
    [InlineData(0, "Worth 0 credits")]
    public static void Worth_Credits_WholeNumberWithAThousandsComma(double credits, string expected) =>
        Assert.Equal(expected, Wording.Worth(credits));

    [Theory]
    [InlineData(0.5, "Worth 1 credit")]
    [InlineData(1.4, "Worth 1 credit")]
    [InlineData(2.5, "Worth 3 credits")]
    [InlineData(719.6, "Worth 720 credits")]
    public static void Worth_Fraction_RoundedAwayFromZeroAndSingularForOne(double credits, string expected) =>
        Assert.Equal(expected, Wording.Worth(credits));

    [Theory]
    [InlineData(684, "684 credits")]
    [InlineData(3600, "3,600 credits")]
    [InlineData(1, "1 credit")]
    [InlineData(0.4, "0 credits")]
    public static void Credits_Amount_WholeNumberWithAThousandsComma(double credits, string expected) =>
        Assert.Equal(expected, Wording.Credits(credits));

    [Fact]
    public static void Invariant_Fraction_PointNotComma() => Assert.Equal("0.5 kg", Wording.Invariant($"{0.5} kg"));
}
