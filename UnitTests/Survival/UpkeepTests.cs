using WriteOff.Core.Survival;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Survival;

public sealed class UpkeepTests
{
    [Fact]
    [Trait("Example", "E11")]
    public static void PassDay_OneDayOnRationBricks_UsesTheGddsFoodWaterAndOxygen()
    {
        var upkeep = new Upkeep(DataFile.Load<SurvivalTunables>("survival.json"));
        var stored = new Supplies { FoodKcal = 20_000, WaterLitres = 30, OxygenKg = 10 };

        var left = upkeep.PassDay(stored, Diet.RationBricks).Supplies;

        Assert.InRange(stored.FoodKcal - left.FoodKcal, 2_500, 3_000);
        Assert.InRange(stored.OxygenKg - left.OxygenKg, 0.8, 0.9);
        Assert.True(stored.WaterLitres - left.WaterLitres >= 3, "a day should use at least 3 L of water");
    }

    [Fact]
    [Trait("Example", "E11")]
    public static void PassDay_OneDayOnFreshFood_RaisesMorale()
    {
        var upkeep = new Upkeep(DataFile.Load<SurvivalTunables>("survival.json"));
        var stored = new Supplies { FoodKcal = 20_000, WaterLitres = 30, OxygenKg = 10 };

        var day = upkeep.PassDay(stored, Diet.Fresh);

        Assert.True(day.MoraleGain > 0, "a day on fresh food should raise morale");
    }

    [Fact]
    [Trait("Example", "E11")]
    public static void PassDay_OneDayOnRationBricks_CostsLessThanFreshFoodAndRaisesNoMorale()
    {
        var upkeep = new Upkeep(DataFile.Load<SurvivalTunables>("survival.json"));
        var stored = new Supplies { FoodKcal = 20_000, WaterLitres = 30, OxygenKg = 10 };

        var rations = upkeep.PassDay(stored, Diet.RationBricks);
        var fresh = upkeep.PassDay(stored, Diet.Fresh);

        Assert.True(rations.FoodCost < fresh.FoodCost, "a day on ration bricks should cost less than one on fresh food");
        Assert.Equal(0, rations.MoraleGain);
    }
}
