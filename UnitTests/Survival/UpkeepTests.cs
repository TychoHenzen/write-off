using WriteOff.Core.Survival;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Survival;

public sealed class UpkeepTests
{
    // Decimal places a store must match to: a day's oxygen, 0.85 kg, is not exact in binary.
    private const int Precision = 9;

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
        };
        Assert.Equal(expected, first);
    }

    [Fact]
    [Trait("Example", "E11")]
    public static void EndDay_OnFreshFood_UsesADayOfEachStoreAndRaisesMoraleIntoTheNextDay()
    {
        var today = StationUpkeep.FirstDay().WithOtherDiet();

        var tomorrow = StationUpkeep.EndDay(today);

        var (stored, left) = (today.Stored, tomorrow.Stored);
        Assert.Equal(2, tomorrow.Number);
        Assert.Equal(Tunables.DailyFoodKcal, stored.FoodKcal - left.FoodKcal, Precision);
        Assert.Equal(Tunables.DailyWaterLitres, stored.WaterLitres - left.WaterLitres, Precision);
        Assert.Equal(Tunables.DailyOxygenKg, stored.OxygenKg - left.OxygenKg, Precision);
        Assert.Equal(Tunables.FreshFoodMorale, tomorrow.Morale - today.Morale);
    }

    [Fact]
    public static void EndDay_OnRationBricks_KeepsMorale()
    {
        var today = StationUpkeep.FirstDay();

        var tomorrow = StationUpkeep.EndDay(today);

        Assert.Equal(today.Morale, tomorrow.Morale);
    }

    [Fact]
    public static void PassDay_LessThanADayStored_EmptiesEachStoreWithoutGoingBelowZero()
    {
        var scraps = new Supplies { FoodKcal = 100, WaterLitres = 1, OxygenKg = 0.1 };

        var left = StationUpkeep.PassDay(scraps, Diet.RationBricks).Supplies;

        Assert.Equal(new Supplies { FoodKcal = 0, WaterLitres = 0, OxygenKg = 0 }, left);
    }
}
