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

    private static StationDay OnFreshFood()
    {
        var first = StationUpkeep.FirstDay();
        return first with { Stored = first.Stored.PlusMeals(FoodGrade.Fresh, Tunables.DailyFoodKcal) };
    }

    [Fact]
    [Trait("Example", "E11")]
    public static void EndDay_OnFreshFood_UsesADayOfEachStoreAndRaisesMoraleIntoTheNextDay()
    {
        var today = OnFreshFood();

        var tomorrow = StationUpkeep.EndDay(today);

        var (stored, left) = (today.Stored, tomorrow.Stored);
        Assert.Equal(2, tomorrow.Number);
        Assert.Equal(Tunables.DailyFoodKcal, stored.FoodKcal - left.FoodKcal, Precision);
        Assert.Equal(Tunables.DailyWaterLitres, stored.WaterLitres - left.WaterLitres, Precision);
        Assert.Equal(Tunables.DailyOxygenKg, stored.OxygenKg - left.OxygenKg, Precision);
        Assert.Equal(Tunables.FreshFoodMorale, tomorrow.Morale - today.Morale);
    }

    [Fact]
    public static void EndDay_OnStandardPacks_KeepsMorale()
    {
        var today = StationUpkeep.FirstDay();

        var tomorrow = StationUpkeep.EndDay(today);

        Assert.Equal(today.Morale, tomorrow.Morale);
    }

    [Fact]
    public static void EndDay_SeveralDaysWithNothingBought_TakesNoCredits()
    {
        var day = StationUpkeep.FirstDay() with { Credits = 40 };

        for (var night = 0; night < 10; night++)
        {
            day = StationUpkeep.EndDay(day);
        }

        Assert.Equal(40, day.Credits);
    }
}
