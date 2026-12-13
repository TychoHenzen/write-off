using WriteOff.Core.Scanning;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Scanning;

public sealed class ReadingTunablesTests
{
    public static TheoryData<double, double> TruthsAndOffsets => new()
    {
        { 1_400_000, 0 }, { 1_400_000, 0.99 }, { 1_400_000, -0.99 }, { 58_761, 0.6 }, { 3, -0.6 }, { 0, -0.9 },
        { 0.4, 0.9 }, { 37.5, 0.45 }, { 99.9, -0.3 },
    };

    [Theory]
    [MemberData(nameof(TruthsAndOffsets))]
    [Trait("Example", "E7")]
    public static void Of_AnyOffsetUnderOne_RangeHoldsTheTruth(double truth, double offset)
    {
        var estimate = Scanned.Reading(1).Of(truth, offset);

        Assert.InRange(truth, estimate.Low, estimate.High);
    }

    [Fact]
    [Trait("Example", "E7")]
    public static void Of_ExamplesMass_ReadsInWholeHundredsOfTonnes()
    {
        var mass = Scanned.Scanner.LongRange.Mass.Of(1_400_000, 0);

        Assert.Equal(new Estimate(1_400_000, 200_000), mass);
    }

    [Fact]
    public static void Of_OffsetOffTheTruth_ReadingIsNotTheTruth()
    {
        var estimate = Scanned.Reading(1).Of(500, 0.4);

        Assert.Equal(new Estimate(520, 50), estimate);
    }

    [Fact]
    public static void Of_SmallTruth_GiveOrTakeIsTheLeast() =>
        Assert.Equal(new Estimate(2, 5), Scanned.Reading(5).Of(2, 0));

    [Fact]
    public static void Of_ReadingBelowZero_ReadsZeroAndWidens() =>
        Assert.Equal(new Estimate(0, 2), Scanned.Reading(1).Of(0, -0.9));
}
