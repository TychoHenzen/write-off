using System.Globalization;
using System.Numerics;
using FsCheck;
using FsCheck.Fluent;
using WriteOff.Core.Tuning;
using Xunit;

namespace WriteOff.UnitTests.Tuning;

public sealed class TuningChecksTests
{
    [Theory]
    [InlineData(1e-9)]
    [InlineData(0.5)]
    [InlineData(double.PositiveInfinity)]
    public static void Positive_AboveZero_NoProblem(double value) => Assert.Empty(TuningChecks.Positive("rate", value));

    [Theory]
    [InlineData(0, "rate must be above 0, was 0")]
    [InlineData(-0.5, "rate must be above 0, was -0.5")]
    [InlineData(double.NaN, "rate must be above 0, was NaN")]
    public static void Positive_ZeroNegativeOrNaN_NamesTheValue(double value, string expected) =>
        Assert.Equal([expected], TuningChecks.Positive("rate", value));

    [Theory]
    [InlineData(1.0001)]
    [InlineData(2.4)]
    public static void Above_PastTheFloor_NoProblem(double value) =>
        Assert.Empty(TuningChecks.Above("roundness", value, 1));

    [Theory]
    [InlineData(1, "roundness must be above 1, was 1")]
    [InlineData(0.5, "roundness must be above 1, was 0.5")]
    [InlineData(double.NaN, "roundness must be above 1, was NaN")]
    public static void Above_OnOrBelowTheFloor_NamesFloorAndValue(double value, string expected) =>
        Assert.Equal([expected], TuningChecks.Above("roundness", value, 1));

    [Fact]
    public static void Positive_CommaDecimalCulture_StillWritesAPoint()
    {
        var previous = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("nl-NL");
        try
        {
            Assert.Equal(["rate must be above 0, was -0.5"], TuningChecks.Positive("rate", -0.5));
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }

    [Fact]
    public static void Positive_Vector_NamesEachBadComponent()
    {
        var problems = TuningChecks.Positive("size", new Vector3(1, 0, -2));

        Assert.Equal(["size.y must be above 0, was 0", "size.z must be above 0, was -2"], problems);
    }

    [Fact]
    public static void Positive_AnyDouble_OneProblemExactlyWhenNotAboveZero() =>
        Prop.ForAll<double>(value => TuningChecks.Positive("rate", value).Count() == (value > 0 ? 0 : 1))
            .QuickCheckThrowOnFailure();
}
