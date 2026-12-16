using WriteOff.Core.Readouts;
using WriteOff.Core.Survival;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Survival;

public sealed class DistressCallTests
{
    // Decimal places a store must match to: a tenth of a store is not exact in binary.
    private const int Precision = 9;

    private static readonly SurvivalTunables Survival = DataFile.Load<SurvivalTunables>("survival.json");

    private static readonly DistressCall Call = new(Survival, DataFile.Load<DistressTunables>("distress.json"));

    [Fact]
    [Trait("Example", "E14")]
    public static void Rescue_TwentyDaysOfFoodAndWater_WakesTheNextMorningWithEighteen()
    {
        var today = OutOfAir(20);

        var morning = Call.Rescue(today);

        Assert.Equal(today.Number + 1, morning.Number);
        Assert.Equal(18 * Survival.DailyFoodKcal, morning.Stored.FoodKcal, Precision);
        Assert.Equal(18 * Survival.DailyWaterLitres, morning.Stored.WaterLitres, Precision);
    }

    [Fact]
    [Trait("Example", "E14")]
    public static void Rescue_OneDayOfFoodAndWaterAndNoAir_WakesWithTwoDaysOfEachStore()
    {
        var morning = Call.Rescue(OutOfAir(1));

        Assert.Equal(2 * Survival.DailyFoodKcal, morning.Stored.FoodKcal, Precision);
        Assert.Equal(2 * Survival.DailyWaterLitres, morning.Stored.WaterLitres, Precision);
        Assert.Equal(2 * Survival.DailyOxygenKg, morning.Stored.OxygenKg, Precision);
    }

    [Fact]
    [Trait("Example", "E16")]
    public static void Notice_TwentyDaysOfFoodAndWater_NamesTheTenderTheLostWreckAndTwoDaysLostOfEach()
    {
        string[] lines = Call.Notice(OutOfAir(20)).Split('\n');

        string[] expected =
        [
            "The Tender took you in",
            "The wreck in the jaws is lost",
            Wording.Invariant($"Food: lost {2 * Survival.DailyFoodKcal:N0} kcal"),
            Wording.Invariant($"Water: lost {2 * Survival.DailyWaterLitres:0.#} L"),
        ];
        Assert.Equal(expected, lines[..expected.Length]);
    }

    [Fact]
    [Trait("Example", "E16")]
    public static void Notice_OneDayOfFoodAndWaterAndNoAir_SaysEachStoreWasRaisedToTwoDays()
    {
        var lines = Call.Notice(OutOfAir(1)).Split('\n');

        Assert.Equal(["Food: raised to 2 days", "Water: raised to 2 days", "Oxygen: raised to 2 days"], lines[2..]);
    }

    // A day on which the station's air has run out with this many days of food and water still in store.
    private static StationDay OutOfAir(double days) =>
        new Upkeep(Survival).FirstDay() with
        {
            Stored = new Supplies
            {
                FoodKcal = days * Survival.DailyFoodKcal,
                WaterLitres = days * Survival.DailyWaterLitres,
                OxygenKg = 0,
            },
        };
}
