using WriteOff.Core.Survival;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Survival;

public sealed class TirednessTests
{
    [Fact]
    public static void Level_AsAPlayDayPasses_RisesFromRestedThroughMildAndHeavyToSevere()
    {
        var tiredness = new Tiredness(Awake.Tunables);
        var levels = new List<TirednessLevel>();
        for (var minutes = 0; minutes < 60; minutes++)
        {
            tiredness.Pass(60);
            levels.Add(tiredness.Level);
        }

        Assert.Equal(
            [TirednessLevel.Rested, TirednessLevel.Mild, TirednessLevel.Heavy, TirednessLevel.Severe],
            levels.Distinct());
    }

    [Fact]
    [Trait("Example", "E12")]
    public static void Pass_MildTiredness_AnnouncesTheNextWaveAFewSecondsBeforeItStarts()
    {
        var tiredness = Awake.Until(TirednessLevel.Mild);

        Awake.PassUntil(tiredness, TirednessPhase.Clear);
        Awake.PassUntil(tiredness, TirednessPhase.Announced);
        var lead = Awake.PassUntil(tiredness, TirednessPhase.Wave);

        Assert.InRange(lead, 2, 10);
    }

    [Theory]
    [Trait("Example", "E12")]
    [InlineData(TirednessLevel.Mild)]
    [InlineData(TirednessLevel.Heavy)]
    public static void Pass_WaveAtMildOrHeavy_MakesTheControlsSluggishForAFewSecondsOnly(TirednessLevel level)
    {
        var tiredness = Awake.Until(level);
        Awake.PassUntil(tiredness, TirednessPhase.Wave);

        var during = tiredness.ControlResponse;
        var length = Awake.PassUntil(tiredness, TirednessPhase.Clear);

        Assert.True(during is > 0 and < 1, $"a wave should slow the controls, not stop them, but was {during}");
        Assert.InRange(length, 2, 10);
        Assert.Equal(1, tiredness.ControlResponse);
    }

    [Fact]
    [Trait("Example", "E12")]
    public static void UseKey_HeldIntoASevereWave_DozesOffAndKeepsTheCutterCuttingWhereItPoints()
    {
        var tiredness = Awake.Until(TirednessLevel.Severe);
        Awake.PassUntil(tiredness, TirednessPhase.Clear);
        for (var seconds = 0.0; tiredness.Phase != TirednessPhase.Wave; seconds += Awake.Tick)
        {
            Assert.True(seconds < 3 * 3600, "three hours should bring a severe wave");
            Assert.True(tiredness.UseKey(UseKeyState.Held), "an awake player's held use key should reach the cutter");
            tiredness.Pass(Awake.Tick);
        }

        var cutting = tiredness.UseKey(UseKeyState.Released);

        Assert.True(cutting, "a player who dozes off holding the cutter should not let go of it");
        Assert.False(tiredness.UseKey(UseKeyState.Interrupted), "an input overlay interrupts even a dozing cutter");
        Assert.False(tiredness.UseKey(UseKeyState.Held), "dozing cannot restart an interrupted cut");
        Assert.Equal(0, tiredness.ControlResponse);
    }

    [Fact]
    [Trait("Example", "E12")]
    public static void UseKey_LetGoDuringTheAnnouncement_StaysLetGoThroughASevereWave()
    {
        var tiredness = Awake.Until(TirednessLevel.Severe);
        Awake.PassUntil(tiredness, TirednessPhase.Announced);
        tiredness.UseKey(UseKeyState.Held);

        tiredness.UseKey(UseKeyState.Released);
        Awake.PassUntil(tiredness, TirednessPhase.Wave);

        Assert.False(tiredness.UseKey(UseKeyState.Released), "a careful player who let go should not be cutting");
    }
}
