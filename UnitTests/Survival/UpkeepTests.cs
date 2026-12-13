using WriteOff.Core.Survival;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Survival;

public sealed class UpkeepTests
{
    private static readonly SurvivalTunables Tunables = DataFile.Load<SurvivalTunables>("survival.json");

    private static readonly Upkeep StationUpkeep = new(Tunables);

    private static readonly Supplies Stored = new() { FoodKcal = 20_000, WaterLitres = 30, OxygenKg = 10 };

    [Fact]
    [Trait("Example", "E11")]
    public static void PassDay_OneDayOnRationBricks_UsesTheGddsFoodWaterAndOxygen()
    {
        var left = StationUpkeep.PassDay(Stored, Diet.RationBricks).Supplies;

        Assert.InRange(Stored.FoodKcal - left.FoodKcal, 2_500, 3_000);
        Assert.InRange(Stored.OxygenKg - left.OxygenKg, 0.8, 0.9);
        Assert.True(Stored.WaterLitres - left.WaterLitres >= 3, "a day should use at least 3 L of water");
    }

    [Fact]
    [Trait("Example", "E11")]
    public static void PassDay_OneDayOnFreshFood_RaisesMorale()
    {
        var day = StationUpkeep.PassDay(Stored, Diet.FreshFood);

        Assert.True(day.MoraleGain > 0, "a day on fresh food should raise morale");
    }

    [Fact]
    [Trait("Example", "E11")]
    public static void PassDay_OneDayOnRationBricks_CostsLessThanFreshFoodAndRaisesNoMorale()
    {
        var rations = StationUpkeep.PassDay(Stored, Diet.RationBricks);
        var fresh = StationUpkeep.PassDay(Stored, Diet.FreshFood);

        Assert.True(rations.FoodCost < fresh.FoodCost, "a day on ration bricks should cost less than fresh food");
        Assert.Equal(0, rations.MoraleGain);
    }

    [Fact]
    public static void FirstDay_Starts_OnDayOneWithTheStartingStoreNoMoraleAndRationBricks()
    {
        var first = StationUpkeep.FirstDay();

        var expected = new StationDay
        {
            Number = 1,
            Stored = Tunables.StartingSupplies,
            Morale = 0,
            Diet = Diet.RationBricks,
            FoodSpent = 0,
        };
        Assert.Equal(expected, first);
    }

    [Fact]
    public static void PassDay_LessThanADayStored_EmptiesEachStoreWithoutGoingBelowZero()
    {
        var scraps = new Supplies { FoodKcal = 100, WaterLitres = 1, OxygenKg = 0.1 };

        var left = StationUpkeep.PassDay(scraps, Diet.RationBricks).Supplies;

        Assert.Equal(new Supplies { FoodKcal = 0, WaterLitres = 0, OxygenKg = 0 }, left);
    }
}
