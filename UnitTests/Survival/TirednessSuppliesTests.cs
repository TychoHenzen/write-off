using WriteOff.Core.Survival;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Survival;

public sealed class TirednessSuppliesTests
{
    private static readonly Wellbeing NoFood = new(true, false, 0);
    private static readonly Wellbeing NoWater = new(false, true, 0);
    private static readonly Wellbeing NoFoodNoWater = new(true, true, 0);

    [Fact]
    [Trait("Example", "E1")]
    public static void Pass_NoFoodInStore_IsMildlyTiredAfter1200SecondsWhereAFedPlayerIsRested()
    {
        Assert.Equal(TirednessLevel.Mild, Awake.LevelAfter(NoFood, 1200));
        Assert.Equal(TirednessLevel.Rested, Awake.LevelAfter(default, 1200));
    }

    [Fact]
    [Trait("Example", "E2")]
    public static void Pass_NoWaterInStore_IsMildlyTiredAfter900SecondsWhereNoFoodAloneIsRested()
    {
        Assert.Equal(TirednessLevel.Mild, Awake.LevelAfter(NoWater, 900));
        Assert.Equal(TirednessLevel.Rested, Awake.LevelAfter(NoFood, 900));
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void Pass_NoFoodAndNoWater_IsMildlyTiredAfter720SecondsWhereNoWaterAloneIsRested()
    {
        Assert.Equal(TirednessLevel.Mild, Awake.LevelAfter(NoFoodNoWater, 720));
        Assert.Equal(TirednessLevel.Rested, Awake.LevelAfter(NoWater, 720));
    }

    [Fact]
    [Trait("Example", "E1")]
    public static void Pass_NoFoodWhileWorking_AddsTheHungerExtraToTheHardWorkExtra()
    {
        var tiredness = new Tiredness(Awake.Tunables) { Wellbeing = NoFood };
        var rate = 1 + Awake.Tunables.HardWorkExtra + Awake.Tunables.Wellbeing.NoFoodExtra;

        // Just short of the first level at the added rate, and just past it.
        var seconds = (int)(Awake.Tunables.MildAfterSeconds / rate);
        for (var second = 0; second < seconds - 1; second++)
        {
            tiredness.UseKey(UseKeyState.Held);
            tiredness.Pass(1);
        }

        Assert.Equal(TirednessLevel.Rested, tiredness.Level);
        tiredness.UseKey(UseKeyState.Held);
        tiredness.Pass(2);
        Assert.Equal(TirednessLevel.Mild, tiredness.Level);
    }

    [Fact]
    [Trait("Example", "E1")]
    public static void Pass_NoFoodOverOneLongCall_PutsTheWaveClockWhereASecondAtATimeDoes()
    {
        var oneCall = new Tiredness(Awake.Tunables) { Wellbeing = NoFood };
        var perSecond = new Tiredness(Awake.Tunables) { Wellbeing = NoFood };

        oneCall.Pass(2400);
        for (var second = 0; second < 2400; second++)
        {
            perSecond.Pass(1);
        }

        var secondsBeforeWaves = Awake.Tunables.MildAfterSeconds / (1 + Awake.Tunables.Wellbeing.NoFoodExtra);
        Assert.Equal(2400 - secondsBeforeWaves, oneCall.State.WaveSeconds, 1);
        Assert.Equal(perSecond.State.WaveSeconds, oneCall.State.WaveSeconds, 1);
    }

    [Fact]
    [Trait("Example", "E1")]
    public static void On_AStoreAtZero_IsGoneAndAStoreWithSomeLeftIsNot()
    {
        var day = new Upkeep(DataFile.Load<SurvivalTunables>("survival.json")).FirstDay();

        var empty = Wellbeing.On(day with { Stored = day.Stored with { FoodKcal = 0, WaterLitres = 0.5 }, Morale = 3 });

        Assert.Equal(new Wellbeing(true, false, 3), empty);
        Assert.Equal(new Wellbeing(false, false, 0), Wellbeing.On(day));
    }

    [Fact]
    public static void Rest_AfterGoingHungry_LeavesTheWellbeingForTheStationToUpdate()
    {
        var tiredness = new Tiredness(Awake.Tunables) { Wellbeing = NoFoodNoWater };
        tiredness.Pass(720);

        tiredness.Rest();

        Assert.Equal(TirednessLevel.Rested, tiredness.Level);
        Assert.Equal(NoFoodNoWater, tiredness.Wellbeing);
    }
}
