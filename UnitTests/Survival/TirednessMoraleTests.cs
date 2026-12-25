using WriteOff.Core.Survival;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Survival;

public sealed class TirednessMoraleTests
{
    private static Wellbeing Morale(double points) => new(false, false, points);

    [Fact]
    [Trait("Example", "E4")]
    public static void Pass_MoraleOfFive_IsStillRestedAfter1900SecondsWhereMoraleZeroIsMildlyTired()
    {
        Assert.Equal(TirednessLevel.Rested, Awake.LevelAfter(Morale(5), 1900));
        Assert.Equal(TirednessLevel.Mild, Awake.LevelAfter(default, 1900));
    }

    [Fact]
    [Trait("Example", "E5")]
    public static void Pass_MoraleBelowZero_IsMildlyTiredAfter1500SecondsWhereMoraleZeroIsRested()
    {
        Assert.Equal(TirednessLevel.Mild, Awake.LevelAfter(Morale(-5), 1500));
        Assert.Equal(TirednessLevel.Rested, Awake.LevelAfter(default, 1500));
    }

    [Fact]
    [Trait("Example", "E6")]
    public static void Pass_MoraleOfTwenty_PutsMildTirednessOffByTenMinutesAtMost()
    {
        Assert.Equal(TirednessLevel.Rested, Awake.LevelAfter(Morale(20), 2300));
        Assert.Equal(TirednessLevel.Mild, Awake.LevelAfter(Morale(20), 2400));
    }

    [Fact]
    [Trait("Example", "E5")]
    public static void Pass_MoraleFarBelowZero_StartsMildTirednessNoSoonerThanTenMinutesEarly()
    {
        Assert.Equal(TirednessLevel.Rested, Awake.LevelAfter(Morale(-20), 1100));
        Assert.Equal(TirednessLevel.Mild, Awake.LevelAfter(Morale(-20), 1200));
    }

    [Fact]
    [Trait("Example", "E6")]
    public static void Wellbeing_MoraleGainedDuringAWave_LeavesNoWaveOnForARestedPlayer()
    {
        var tiredness = new Tiredness(Awake.Tunables);
        Awake.PassUntil(tiredness, TirednessPhase.Wave);
        Assert.NotEqual(TirednessLevel.Rested, tiredness.Level);

        tiredness.Wellbeing = Morale(20);

        Assert.Equal(TirednessLevel.Rested, tiredness.Level);
        Assert.Equal(TirednessPhase.Clear, tiredness.Phase);
        Assert.Equal(0, tiredness.Haze);
        Assert.Equal(1, tiredness.ControlResponse);
    }

    [Fact]
    [Trait("Example", "E4")]
    public static void Pass_GoodMorale_MovesHeavyAndSevereTirednessLaterToo()
    {
        var heavy = (int)Awake.Tunables.HeavyAfterSeconds;
        var severe = (int)Awake.Tunables.SevereAfterSeconds;

        Assert.Equal(TirednessLevel.Mild, Awake.LevelAfter(Morale(5), heavy + 100));
        Assert.Equal(TirednessLevel.Heavy, Awake.LevelAfter(Morale(5), heavy + 301));
        Assert.Equal(TirednessLevel.Heavy, Awake.LevelAfter(Morale(5), severe + 100));
        Assert.Equal(TirednessLevel.Severe, Awake.LevelAfter(Morale(5), severe + 301));
    }

    [Fact]
    [Trait("Example", "E5")]
    public static void Pass_MoraleBelowZero_StartsTheWavesSoonerToo()
    {
        var low = new Tiredness(Awake.Tunables) { Wellbeing = Morale(-5) };
        var level = new Tiredness(Awake.Tunables);

        var lowWait = Awake.PassUntil(low, TirednessPhase.Announced);
        var levelWait = Awake.PassUntil(level, TirednessPhase.Announced);

        Assert.InRange(levelWait - lowWait, 299, 301);
    }
}
