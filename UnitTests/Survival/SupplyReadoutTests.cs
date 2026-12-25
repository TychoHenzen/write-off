using WriteOff.Core.Survival;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Survival;

public sealed class SupplyReadoutTests
{
    private static readonly SurvivalTunables Tunables = DataFile.Load<SurvivalTunables>("survival.json");

    [Fact]
    [Trait("Example", "E11")]
    public static void Of_FirstDay_ShowsTheDayEachStoreWithItsDailyUseMoraleAndTheNextMeal()
    {
        var today = new Upkeep(Tunables).FirstDay();

        var lines = SupplyReadout.Of(today, Tunables).Split('\n');

        string[] expected =
        [
            "Day 1",
            "Food 13,750 kcal, uses 2,750 kcal a day",
            "Water 20 L, uses 4 L a day",
            "Oxygen 4.25 kg, uses 0.85 kg a day",
            "Power 60 kWh, uses 12 kWh a day",
            "Suit stock 5 kits, uses 1 a day",
            "Medical treatments 0",
            "Health 100 of 100",
            "Morale 0",
            "Next meal: standard packs",
        ];
        Assert.Equal(expected, lines);
    }

    [Theory]
    [InlineData(FoodGrade.Fresh, "Next meal: fresh food")]
    [InlineData(FoodGrade.Standard, "Next meal: standard packs")]
    [InlineData(FoodGrade.RationBricks, "Next meal: ration bricks")]
    public static void Of_FoodOfOneGrade_NamesItAsTheNextMeal(FoodGrade grade, string expected)
    {
        var empty = new Supplies { FoodKcal = 0, WaterLitres = 0, OxygenKg = 0 };
        var today = new Upkeep(Tunables).FirstDay() with { Stored = empty.PlusMeals(grade, 100) };

        var lines = SupplyReadout.Of(today, Tunables).Split('\n');

        Assert.Equal(expected, lines[^1]);
    }

    [Fact]
    public static void Of_NoFood_SaysThereIsNoNextMeal()
    {
        var empty = new Supplies { FoodKcal = 0, WaterLitres = 0, OxygenKg = 0 };
        var today = new Upkeep(Tunables).FirstDay() with { Stored = empty };

        var lines = SupplyReadout.Of(today, Tunables).Split('\n');

        Assert.Equal("Next meal: nothing", lines[^1]);
    }
}
