using WriteOff.Core.Survival;
using WriteOff.UnitTests.Support;
using Xunit;
using static WriteOff.UnitTests.Support.Rescues;

namespace WriteOff.UnitTests.Survival;

/// <summary>What running out of food and water must leave alone: the day, the air and the distress call.</summary>
public sealed class TirednessKeepsTests
{
    // Morale far below the floor the tunables clamp it to, so the player is as badly off as the design lets them be.
    private static readonly Wellbeing Worst = new(true, true, -1000);

    [Fact]
    public static void EndDay_TheDayBothStoresRunOut_StartsAnotherDayWithBothEmptyAndTheAirUsedAsEver()
    {
        var today = OutOfAir(0) with
        {
            Stored = new Supplies { FoodKcal = 1, WaterLitres = 0.1, OxygenKg = 3 * Tunables.DailyOxygenKg },
        };

        var next = new Upkeep(Tunables).EndDay(today);

        Assert.Equal(today.Number + 1, next.Number);
        Assert.Equal(0, next.Stored.FoodKcal);
        Assert.Equal(0, next.Stored.WaterLitres);
        Assert.Equal(2 * Tunables.DailyOxygenKg, next.Stored.OxygenKg, 9);
    }

    [Fact]
    public static void Pass_BothStoresGoneAndMoraleAtTheFloor_LeavesThePlayerRestedForTheFirstMinute()
    {
        Assert.Equal(TirednessLevel.Rested, Awake.LevelAfter(Worst, 60));
    }

    [Fact]
    public static void Rest_AfterAnHourWithBothStoresGoneAndMoraleAtTheFloor_ClearsTheTiredness()
    {
        var tiredness = new Tiredness(Awake.Tunables) { Wellbeing = Worst };
        tiredness.Pass(3600);

        tiredness.Rest();

        Assert.Equal(TirednessLevel.Rested, tiredness.Level);
    }

    [Fact]
    public static void Rescue_AirGoneAndFoodAndWaterGone_RaisesBothStoresSoThePlayerTiresAtTheOrdinaryPace()
    {
        var today = OutOfAir(0);

        var morning = Call.Rescue(today);

        Assert.Equal(today.Number + 1, morning.Number);
        Assert.Equal(new Wellbeing(false, false, today.Morale), Wellbeing.On(morning));
        Assert.Equal(TirednessLevel.Rested, Awake.LevelAfter(Wellbeing.On(morning), 1200));
    }
}
