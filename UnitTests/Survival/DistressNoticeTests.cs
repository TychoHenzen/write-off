using WriteOff.Core.Readouts;
using Xunit;
using static WriteOff.UnitTests.Support.Rescues;

namespace WriteOff.UnitTests.Survival;

public sealed class DistressNoticeTests
{
    private const string Tender = "Your distress call was answered: the Tender took you in";
    private const string LostWreck = "The wreck in your jaws is lost";

    [Fact]
    [Trait("Example", "E16")]
    public static void Notice_TwentyDaysOfFoodAndWater_NamesTheTenderTheLostWreckAndTenPercentLostOfEach()
    {
        string[] lines = Call.Notice(OutOfAir(20)).Split('\n');

        string[] expected =
        [
            Tender,
            LostWreck,
            Wording.Invariant($"Food: lost {2 * Tunables.DailyFoodKcal:N0} kcal (10%)"),
            Wording.Invariant($"Water: lost {2 * Tunables.DailyWaterLitres:0.#} L (10%)"),
        ];
        Assert.Equal(expected, lines[..expected.Length]);
    }

    [Fact]
    [Trait("Example", "E16")]
    public static void Notice_OneDayOfFoodAndWaterAndNoAir_SaysEachStoreWasRaisedToTwoDays()
    {
        var lines = Call.Notice(OutOfAir(1)).Split('\n');

        string[] expected = [Tender, LostWreck, "Food: raised to 2 days", "Water: raised to 2 days"];
        Assert.Equal(expected, lines[..^1]);
        Assert.Equal("Oxygen: raised to 2 days", lines[^1]);
    }

    [Fact]
    [Trait("Example", "E16")]
    public static void Notice_TwoPointOneDaysOfFood_SaysTheShareItReallyLostNotTheRescuesFraction()
    {
        var lines = Call.Notice(OutOfAir(2.1)).Split('\n');

        Assert.Equal(Wording.Invariant($"Food: lost {0.1 * Tunables.DailyFoodKcal:N0} kcal (5%)"), lines[2]);
    }
}
