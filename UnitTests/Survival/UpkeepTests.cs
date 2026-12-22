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
    public static void PassDay_OneDay_UsesTheGddsFoodWaterAndOxygen()
    {
        var left = StationUpkeep.PassDay(Stored).Supplies;

        Assert.InRange(Stored.FoodKcal - left.FoodKcal, 2_500, 3_000);
        Assert.InRange(Stored.OxygenKg - left.OxygenKg, 0.8, 0.9);
        Assert.True(Stored.WaterLitres - left.WaterLitres >= 3, "a day should use at least 3 L of water");
    }

    [Fact]
    public static void PassDay_OneDay_UsesADayOfPowerAndSuitStockButNoFuelOrTreatment()
    {
        var stored = Stored with { PowerKwh = 50, SuitKits = 3, FuelKg = 200, MedicalTreatments = 2 };

        var left = StationUpkeep.PassDay(stored).Supplies;

        Assert.Equal(50 - Tunables.DailyPowerKwh, left.PowerKwh);
        Assert.Equal(3 - Tunables.DailySuitKits, left.SuitKits);
        Assert.Equal((200, 2), (left.FuelKg, left.MedicalTreatments));
    }

    [Fact]
    [Trait("Example", "E11")]
    public static void PassDay_OneDayOnFreshFood_RaisesMorale()
    {
        var day = StationUpkeep.PassDay(Stored with { FreshKcal = Tunables.DailyFoodKcal });

        Assert.Equal(Tunables.FreshFoodMorale, day.MoraleGain);
        Assert.Equal(0, day.Supplies.FreshKcal);
    }

    [Fact]
    public static void PassDay_OneDayOnStandardPacks_LeavesMoraleAndTheBricks()
    {
        var day = StationUpkeep.PassDay(Stored with { BrickKcal = 5_000 });

        Assert.Equal(0, day.MoraleGain);
        Assert.Equal(5_000, day.Supplies.BrickKcal);
    }

    [Fact]
    public static void PassDay_OneDayOnRationBricks_LowersMorale()
    {
        var day = StationUpkeep.PassDay(Stored with { FoodKcal = 5_000, BrickKcal = 5_000 });

        Assert.Equal(-Tunables.RationBricksMoraleLoss, day.MoraleGain);
        Assert.Equal(5_000 - Tunables.DailyFoodKcal, day.Supplies.BrickKcal);
    }

    [Fact]
    public static void PassDay_HalfFreshAndHalfBricks_WeighsMoraleByWhatWasEaten()
    {
        var half = Tunables.DailyFoodKcal / 2;
        var mixed = Stored with { FoodKcal = 2 * half, FreshKcal = half, BrickKcal = half };

        var day = StationUpkeep.PassDay(mixed);

        var expected = (Tunables.FreshFoodMorale - Tunables.RationBricksMoraleLoss) / 2;
        Assert.Equal(expected, day.MoraleGain, 9);
        Assert.Equal(0, day.Supplies.FoodKcal);
    }

    [Fact]
    public static void FirstDay_Starts_OnDayOneWithTheStartingStoreAndNoMorale()
    {
        var first = StationUpkeep.FirstDay();

        Assert.Equal(new StationDay { Number = 1, Stored = Tunables.StartingSupplies, Morale = 0 }, first);
    }

    [Fact]
    public static void PassDay_LessThanADayStored_EmptiesEachStoreWithoutGoingBelowZero()
    {
        var scraps = new Supplies { FoodKcal = 100, WaterLitres = 1, OxygenKg = 0.1, PowerKwh = 1, SuitKits = 0.5 };

        var left = StationUpkeep.PassDay(scraps).Supplies;

        Assert.Equal(new Supplies { FoodKcal = 0, WaterLitres = 0, OxygenKg = 0 }, left);
    }
}
