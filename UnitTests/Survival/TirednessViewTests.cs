using WriteOff.Core.Survival;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Survival;

/// <summary>What a player sees and feels of a wave: the softening view, the dozing eyes and the drifting hand.</summary>
public sealed class TirednessViewTests
{
    [Fact]
    [Trait("Example", "E12")]
    public static void Haze_AnnouncedWave_BuildsFromClearToFullBeforeTheWaveStarts()
    {
        var tiredness = Awake.Until(TirednessLevel.Mild);
        Awake.PassUntil(tiredness, TirednessPhase.Clear);
        var clear = tiredness.Haze;
        Awake.PassUntil(tiredness, TirednessPhase.Announced);
        var hazes = new List<double> { tiredness.Haze };
        while (tiredness.Phase == TirednessPhase.Announced)
        {
            tiredness.Pass(Awake.Tick);
            hazes.Add(tiredness.Haze);
        }

        Assert.Equal(0, clear);
        Assert.InRange(hazes[0], 0, 0.1);
        Assert.Equal(hazes.Order(), hazes);
        Assert.InRange(hazes[^2], 0.9, 1);
        Assert.Equal(1, tiredness.Haze);
    }

    [Fact]
    [Trait("Example", "E12")]
    public static void Haze_WaveHasPassed_ClearsTheView()
    {
        var tiredness = Awake.Until(TirednessLevel.Mild);
        Awake.PassUntil(tiredness, TirednessPhase.Wave);

        Awake.PassUntil(tiredness, TirednessPhase.Clear);

        Assert.Equal(0, tiredness.Haze);
    }

    [Theory]
    [Trait("Example", "E12")]
    [InlineData(TirednessLevel.Mild)]
    [InlineData(TirednessLevel.Heavy)]
    public static void Dozing_WaveAtMildOrHeavy_KeepsTheEyesOpen(TirednessLevel level)
    {
        var tiredness = Awake.Until(level);

        Awake.PassUntil(tiredness, TirednessPhase.Wave);

        Assert.False(tiredness.Dozing);
    }

    [Fact]
    [Trait("Example", "E12")]
    public static void Dozing_SevereWave_ShutsTheEyesOnlyOnceTheWaveStarts()
    {
        var tiredness = Awake.Until(TirednessLevel.Severe);
        Awake.PassUntil(tiredness, TirednessPhase.Announced);
        var announced = tiredness.Dozing;

        Awake.PassUntil(tiredness, TirednessPhase.Wave);

        Assert.False(announced, "the player should not doze before the wave starts");
        Assert.True(tiredness.Dozing);
    }
}
