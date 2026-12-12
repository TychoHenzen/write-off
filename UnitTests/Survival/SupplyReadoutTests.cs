using WriteOff.Core.Survival;
using Xunit;

namespace WriteOff.UnitTests.Survival;

public sealed class SupplyReadoutTests
{
    private static readonly SurvivalTunables Tunables = new()
    {
        DailyFoodKcal = 2_750,
        DailyWaterLitres = 4,
        DailyOxygenKg = 0.85,
        FreshFoodMorale = 1,
        RationBricksCost = 20,
        FreshFoodCost = 60,
        StartingSupplies = new Supplies { FoodKcal = 13_750, WaterLitres = 20, OxygenKg = 4.25 },
    };

    [Fact]
    [Trait("Example", "E11")]
    public static void Of_FirstDay_ShowsTheDayEachStoreWithItsDailyUseMoraleAndBothFoods()
    {
        var today = new Upkeep(Tunables).FirstDay();

        var lines = SupplyReadout.Of(today, Tunables).Split('\n');

        string[] expected =
        [
            "Day 1",
            "Food 13,750 kcal, uses 2,750 kcal a day",
            "Water 20 L, uses 4 L a day",
            "Oxygen 4.25 kg, uses 0.85 kg a day",
            "Morale 0",
            "Spent on food 0 cr",
            "Diet: ration bricks",
            "Fresh food: 60 cr a day, +1 morale a day",
            "Ration bricks: 20 cr a day, no morale",
        ];
        Assert.Equal(expected, lines);
    }

    [Fact]
    [Trait("Example", "E11")]
    public static void Of_DayAfterFreshFood_ShowsTheLowerStoresTheMoraleGainedTheFoodSpentAndTheDiet()
    {
        var upkeep = new Upkeep(Tunables);
        var tomorrow = upkeep.EndDay(upkeep.FirstDay().WithOtherDiet());

        var lines = SupplyReadout.Of(tomorrow, Tunables).Split('\n');

        Assert.Equal(
            ["Day 2", "Food 11,000 kcal, uses 2,750 kcal a day", "Water 16 L, uses 4 L a day"],
            lines[..3]);
        Assert.Equal(
            ["Oxygen 3.4 kg, uses 0.85 kg a day", "Morale 1", "Spent on food 60 cr", "Diet: fresh food"],
            lines[3..7]);
    }
}
