using WriteOff.Core.Readouts;
using WriteOff.Core.Survival;
using Xunit;
using static WriteOff.UnitTests.Support.Rescues;

namespace WriteOff.UnitTests.Survival;

public sealed class DistressNoticeTests
{
    private const string Tender = "Your distress call was answered: the Tender took you in";
    private const string LostWreck = "The wreck in your jaws is lost";
    private const string NoWreck = "Your jaws were empty, so no wreck is lost";

    [Fact]
    [Trait("Example", "E16")]
    public static void Notice_TwentyDaysOfFoodAndWater_NamesTheTenderTheLostWreckAndTenPercentLostOfEach()
    {
        string[] lines = Call.Notice(OutOfAir(20), JawsState.Full).Split('\n');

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
        var lines = Call.Notice(OutOfAir(1), JawsState.Full).Split('\n');

        string[] expected = [Tender, LostWreck, "Food: raised to 2 days", "Water: raised to 2 days"];
        Assert.Equal(expected, lines[..^1]);
        Assert.Equal("Oxygen: raised to 2 days", lines[^1]);
    }

    [Fact]
    [Trait("Example", "E16")]
    public static void Notice_TwoPointOneDaysOfFood_SaysTheShareItReallyLostNotTheRescuesFraction()
    {
        var lines = Call.Notice(OutOfAir(2.1), JawsState.Full).Split('\n');

        Assert.Equal(Wording.Invariant($"Food: lost {0.1 * Tunables.DailyFoodKcal:N0} kcal (5%)"), lines[2]);
    }

    [Fact]
    [Trait("Example", "E16")]
    public static void Notice_EmptyJaws_SaysNoWreckIsLostAndKeepsTheLinesOfTheStores()
    {
        var full = Call.Notice(OutOfAir(20), JawsState.Full).Split('\n');

        var empty = Call.Notice(OutOfAir(20), JawsState.Empty).Split('\n');

        Assert.Equal([Tender, NoWreck], empty[..2]);
        Assert.Equal(full[2..], empty[2..]);
    }

    [Fact]
    [Trait("Example", "E5")]
    public static void Notice_Rescue_SaysThePlayerWasTreated()
    {
        var today = OutOfAir(1) with { Stored = OutOfAir(1).Stored with { Health = 0 } };

        Assert.Contains("Your injuries were treated", Call.Notice(today, JawsState.Full));
    }
}
