using WriteOff.Core.Survival;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Survival;

/// <summary>When a player is first told a wave is coming, which the debug keys jump to.</summary>
public sealed class WaveScheduleTests
{
    private const double Slack = 0.5;

    [Theory]
    [Trait("Example", "E12")]
    [InlineData(TirednessLevel.Mild)]
    [InlineData(TirednessLevel.Heavy)]
    [InlineData(TirednessLevel.Severe)]
    public static void NextAnnouncement_FromTheStartOfALevel_IsWhenAPlayerAtThatLevelIsFirstToldAWaveComes(
        TirednessLevel level)
    {
        var start = StartOf(level);
        var tiredness = Awake.Until(level);

        var waited = Awake.PassUntil(tiredness, TirednessPhase.Announced);

        var next = WaveSchedule.NextAnnouncement(Awake.Tunables, start);
        Assert.InRange(next, start + waited - Slack, start + waited + Slack);
        Assert.Equal(level, tiredness.Level);
    }

    [Fact]
    [Trait("Example", "E12")]
    public static void NextAnnouncement_OnceAnAnnouncementHasStarted_IsTheFollowingWaves()
    {
        var first = WaveSchedule.NextAnnouncement(Awake.Tunables, Awake.Tunables.MildAfterSeconds);
        var tiredness = Awake.Until(TirednessLevel.Mild);
        tiredness.Pass(first - Awake.Tunables.MildAfterSeconds);
        Assert.Equal(TirednessPhase.Announced, tiredness.Phase);

        var gone = Awake.PassUntil(tiredness, TirednessPhase.Wave)
            + Awake.PassUntil(tiredness, TirednessPhase.Clear)
            + Awake.PassUntil(tiredness, TirednessPhase.Announced);

        var second = WaveSchedule.NextAnnouncement(Awake.Tunables, first + 1);
        Assert.InRange(second, first + gone - Slack, first + gone + Slack);
    }

    private static double StartOf(TirednessLevel level) => level switch
    {
        TirednessLevel.Mild => Awake.Tunables.MildAfterSeconds,
        TirednessLevel.Heavy => Awake.Tunables.HeavyAfterSeconds,
        TirednessLevel.Severe => Awake.Tunables.SevereAfterSeconds,
        _ => throw new ArgumentOutOfRangeException(nameof(level), level, "a rested player has no waves"),
    };
}
