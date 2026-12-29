using WriteOff.Core.Survival;
using WriteOff.UnitTests.Support;
using Xunit;
using static WriteOff.UnitTests.Support.Rescues;

namespace WriteOff.UnitTests.Survival;

public sealed class DistressCallTests
{
    // Decimal places a store must match to: a tenth of a store is not exact in binary.
    private const int Precision = 9;

    [Fact]
    [Trait("Example", "E14")]
    public static void Rescue_TwentyDaysOfFoodAndWater_WakesTheNextMorningWithEighteen()
    {
        var today = OutOfAir(20);

        var morning = Call.Rescue(today);

        Assert.Equal(today.Number + 1, morning.Number);
        Assert.Equal(18 * Tunables.DailyFoodKcal, morning.Stored.FoodKcal, Precision);
        Assert.Equal(18 * Tunables.DailyWaterLitres, morning.Stored.WaterLitres, Precision);
    }

    [Fact]
    [Trait("Example", "E5")]
    public static void Rescue_HealthAtZero_WakesWithFiftyHealth()
    {
        var today = OutOfAir(20) with { Stored = OutOfAir(20).Stored with { Health = 0 } };

        var morning = Call.Rescue(today);

        Assert.Equal(Health.RescueHealth, morning.Stored.Health);
    }

    [Fact]
    [Trait("Example", "E4")]
    public static void Rescue_ThirstTakesHealthToZero_WakesWithWaterAndFiftyHealth()
    {
        var survival = DataFile.Load<SurvivalTunables>("survival.json");
        var supplied = OutOfAir(20);
        var today = supplied with
        {
            Stored = supplied.Stored with { Health = 20, WaterLitres = 0 },
        };
        var night = new Upkeep(survival).EndDay(today);

        var morning = Call.Rescue(night);

        Assert.Equal(0, night.Stored.Health);
        Assert.Equal(2 * survival.DailyWaterLitres, morning.Stored.WaterLitres);
        Assert.Equal(Health.RescueHealth, morning.Stored.Health);
    }

    [Fact]
    public static void Rescue_HealthAboveZero_LeavesItAlone()
    {
        var today = OutOfAir(20) with { Stored = OutOfAir(20).Stored with { Health = 60 } };

        Assert.Equal(60, Call.Rescue(today).Stored.Health);
    }

    [Fact]
    [Trait("Example", "E14")]
    public static void Rescue_OneDayOfFoodAndWaterAndNoAir_WakesWithTwoDaysOfEachStore()
    {
        var morning = Call.Rescue(OutOfAir(1));

        Assert.Equal(2 * Tunables.DailyFoodKcal, morning.Stored.FoodKcal, Precision);
        Assert.Equal(2 * Tunables.DailyWaterLitres, morning.Stored.WaterLitres, Precision);
        Assert.Equal(2 * Tunables.DailyOxygenKg, morning.Stored.OxygenKg, Precision);
    }

    [Fact]
    public static void Rescue_CountedInTheBuiltModulesUse_FloorsEachStoreAtTheDaysOfThatLowerUse()
    {
        var built = OutOfAir(1) with { Modules = [.. Trading.Modules.Modules.Select(module => module.Id)] };
        var use = Trading.Shelf.Use(built);
        var tunables = DataFile.Load<DistressTunables>("distress.json");

        var morning = new DistressCall(use, tunables, Health).Rescue(built);

        Assert.True(use.DailyOxygenKg < Tunables.DailyOxygenKg);
        Assert.Equal(tunables.MinimumDays * use.DailyOxygenKg, morning.Stored.OxygenKg, Precision);
    }

    [Fact]
    [Trait("Example", "E16")]
    public static void WithoutAir_AnyDay_HoldsTwentyDaysOfFoodAndWaterAndNoOxygenOnTheSameDay()
    {
        var today = OutOfAir(1) with { Number = 4, Morale = 3, Stored = Tunables.StartingSupplies };

        var stocked = Call.WithoutAir(today);

        Assert.Equal(today with { Stored = stocked.Stored }, stocked);
        Assert.Equal(20 * Tunables.DailyFoodKcal, stocked.Stored.FoodKcal, Precision);
        Assert.Equal(20 * Tunables.DailyWaterLitres, stocked.Stored.WaterLitres, Precision);
        Assert.Equal(0, stocked.Stored.OxygenKg);
    }
}
