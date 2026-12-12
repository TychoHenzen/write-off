using WriteOff.Core.Survival;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Survival;

public sealed class UpkeepEndDayTests
{
    // Decimal places a store must match to: a day's oxygen, 0.85 kg, is not exact in binary.
    private const int Precision = 9;

    private static readonly SurvivalTunables Tunables = DataFile.Load<SurvivalTunables>("survival.json");

    private static readonly Upkeep StationUpkeep = new(Tunables);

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
    [Trait("Example", "E11")]
    public static void EndDay_OnFreshFood_SpendsADayOfFreshFood()
    {
        var today = StationUpkeep.FirstDay().WithOtherDiet();

        var tomorrow = StationUpkeep.EndDay(today);

        Assert.Equal(Tunables.FreshFoodCost, tomorrow.FoodSpent);
    }

    [Fact]
    [Trait("Example", "E11")]
    public static void EndDay_OnRationBricks_SpendsLessThanOnFreshFood()
    {
        var today = StationUpkeep.FirstDay();

        var onRations = StationUpkeep.EndDay(today);
        var onFresh = StationUpkeep.EndDay(today.WithOtherDiet());

        Assert.True(onRations.FoodSpent < onFresh.FoodSpent, "a day on ration bricks should cost less than fresh food");
    }

    [Fact]
    public static void EndDay_SeveralDays_AddsUpWhatEachDaysFoodCost()
    {
        var onRations = StationUpkeep.EndDay(StationUpkeep.FirstDay());

        var thenFresh = StationUpkeep.EndDay(onRations.WithOtherDiet());

        Assert.Equal(Tunables.RationBricksCost + Tunables.FreshFoodCost, thenFresh.FoodSpent);
    }
}
