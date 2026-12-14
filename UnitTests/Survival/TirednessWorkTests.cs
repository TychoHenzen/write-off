using WriteOff.Core.Survival;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Survival;

public sealed class TirednessWorkTests
{
    private const double Slack = 1.5;

    [Theory]
    [Trait("Example", "E12")]
    [InlineData(TirednessLevel.Mild)]
    [InlineData(TirednessLevel.Heavy)]
    [InlineData(TirednessLevel.Severe)]
    public static void Pass_WhileTheUseKeyIsHeld_ReachesEachLevelFasterByTheHardWorkRate(TirednessLevel level)
    {
        var idle = Awake.SecondsTo(level, UseKeyState.Released);

        var working = Awake.SecondsTo(level, UseKeyState.Held);

        var expected = idle / (1 + Awake.Tunables.HardWorkExtra);
        Assert.InRange(working, expected - Slack, expected + Slack);
    }

    [Fact]
    [Trait("Example", "E12")]
    public static void Pass_UseKeyLetGo_TiresAtTheIdlePaceAgain()
    {
        var tiredness = new Tiredness(Awake.Tunables);
        var worked = Awake.Tunables.MildAfterSeconds / 4;
        for (var seconds = 0; seconds < worked; seconds++)
        {
            tiredness.UseKey(UseKeyState.Held);
            tiredness.Pass(1);
        }

        var rest = 0;
        for (; tiredness.Level != TirednessLevel.Mild; rest++)
        {
            tiredness.UseKey(UseKeyState.Released);
            tiredness.Pass(1);
        }

        var left = Awake.Tunables.MildAfterSeconds - (worked * (1 + Awake.Tunables.HardWorkExtra));
        Assert.InRange(rest, left - Slack, left + Slack);
    }

    [Fact]
    [Trait("Example", "E12")]
    public static void Pass_WhileTheUseKeyIsHeld_StillAnnouncesTheWaveForItsWholeLength()
    {
        var tiredness = Awake.Until(TirednessLevel.Mild);
        var announced = 0.0;
        for (var seconds = 0.0; tiredness.Phase != TirednessPhase.Wave; seconds += Awake.Tick)
        {
            Assert.True(seconds < 3600, "an hour of play should bring a wave");
            tiredness.UseKey(UseKeyState.Held);
            tiredness.Pass(Awake.Tick);
            announced += tiredness.Phase == TirednessPhase.Announced ? Awake.Tick : 0;
        }

        Assert.InRange(announced, Awake.Tunables.AnnounceSeconds - Slack, Awake.Tunables.AnnounceSeconds + Slack);
    }

    [Theory]
    [Trait("Example", "E12")]
    [InlineData(TirednessLevel.Mild)]
    [InlineData(TirednessLevel.Heavy)]
    [InlineData(TirednessLevel.Severe)]
    public static void Rest_InTheMiddleOfAWave_ClearsTheTirednessAndTheWaves(TirednessLevel level)
    {
        var tiredness = Awake.Until(level);
        Awake.PassUntil(tiredness, TirednessPhase.Wave);
        tiredness.Pass(Awake.Tunables.MildWaveSeconds / 2);

        tiredness.Rest();

        Assert.Equal(TirednessLevel.Rested, tiredness.Level);
        Assert.Equal(TirednessPhase.Clear, tiredness.Phase);
        Assert.Equal(1, tiredness.ControlResponse);
        Assert.Equal(0, tiredness.Haze);
        Assert.Equal(System.Numerics.Vector2.Zero, tiredness.AimDrift);
    }

    [Fact]
    [Trait("Example", "E12")]
    public static void Rest_AfterAWorkingDay_TiresAtTheSamePaceAsAPlayerWhoNeverWorked()
    {
        var tiredness = Awake.Until(TirednessLevel.Severe);
        tiredness.UseKey(UseKeyState.Held);
        tiredness.Rest();

        var waited = Awake.PassUntil(tiredness, TirednessPhase.Announced);

        var fresh = Awake.PassUntil(new Tiredness(Awake.Tunables), TirednessPhase.Announced);
        Assert.InRange(waited, fresh - Awake.Tick, fresh + Awake.Tick);
    }
}
