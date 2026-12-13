using WriteOff.Core.Survival;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Survival;

public sealed class TirednessTests
{
    private const double Tick = 0.1;

    private static readonly TirednessTunables Tunables = DataFile.Load<TirednessTunables>("tiredness.json");

    [Fact]
    [Trait("Example", "E12")]
    public static void Pass_MildTiredness_AnnouncesTheNextWaveAFewSecondsBeforeItStarts()
    {
        var tiredness = AwakeUntil(TirednessLevel.Mild);

        PassUntil(tiredness, TirednessPhase.Clear);
        PassUntil(tiredness, TirednessPhase.Announced);
        var lead = PassUntil(tiredness, TirednessPhase.Wave);

        Assert.InRange(lead, 2, 10);
    }

    [Fact]
    [Trait("Example", "E12")]
    public static void Pass_MildWave_MakesTheControlsSluggishForAFewSecondsOnly()
    {
        var tiredness = AwakeUntil(TirednessLevel.Mild);
        PassUntil(tiredness, TirednessPhase.Wave);

        var during = tiredness.ControlResponse;
        var length = PassUntil(tiredness, TirednessPhase.Clear);

        Assert.True(during is > 0 and < 1, $"a mild wave should slow the controls, not stop them, but was {during}");
        Assert.InRange(length, 2, 10);
        Assert.Equal(1, tiredness.ControlResponse);
    }

    [Fact]
    [Trait("Example", "E12")]
    public static void UseKey_HeldIntoASevereWave_DozesOffAndKeepsTheCutterCuttingWhereItPoints()
    {
        var tiredness = AwakeUntil(TirednessLevel.Severe);
        PassUntil(tiredness, TirednessPhase.Clear);
        for (var seconds = 0.0; tiredness.Phase != TirednessPhase.Wave; seconds += Tick)
        {
            Assert.True(seconds < 3 * 3600, "three hours should bring a severe wave");
            Assert.True(tiredness.UseKey(pressed: true), "an awake player's held use key should reach the cutter");
            tiredness.Pass(Tick);
        }

        var cutting = tiredness.UseKey(pressed: false);

        Assert.True(cutting, "a player who dozes off holding the cutter should not let go of it");
        Assert.Equal(0, tiredness.ControlResponse);
    }

    /// <summary>A player who stays awake, a minute at a time, until tiredness reaches <paramref name="level"/>.</summary>
    private static Tiredness AwakeUntil(TirednessLevel level)
    {
        var tiredness = new Tiredness(Tunables);
        for (var minutes = 0; tiredness.Level != level; minutes++)
        {
            Assert.True(minutes < 48 * 60, $"two days awake should reach {level} tiredness");
            tiredness.Pass(60);
        }

        return tiredness;
    }

    /// <summary>Lets time pass in short ticks until the wave phase is <paramref name="phase"/>, and returns how long.</summary>
    private static double PassUntil(Tiredness tiredness, TirednessPhase phase)
    {
        var seconds = 0.0;
        while (tiredness.Phase != phase)
        {
            Assert.True(seconds < 3 * 3600, $"three hours should reach the {phase} phase");
            tiredness.Pass(Tick);
            seconds += Tick;
        }

        return seconds;
    }
}
