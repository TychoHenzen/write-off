using System.Numerics;
using WriteOff.Core.Survival;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Survival;

/// <summary>How a heavy wave takes the player's hand off the mark.</summary>
public sealed class TirednessDriftTests
{
    [Fact]
    [Trait("Example", "E12")]
    public static void AimDrift_HeavyWave_TakesTheHandOffTheMarkAndBringsItBackByTheWavesEnd()
    {
        var tiredness = Awake.Until(TirednessLevel.Heavy);
        Awake.PassUntil(tiredness, TirednessPhase.Wave);
        var start = tiredness.AimDrift.Length();
        var worst = 0f;
        while (tiredness.Phase == TirednessPhase.Wave)
        {
            worst = MathF.Max(worst, tiredness.AimDrift.Length());
            tiredness.Pass(Awake.Tick);
        }

        var peak = (float)Awake.Tunables.HeavyDriftRadians;
        Assert.InRange(start, 0, peak / 4);
        Assert.InRange(worst, peak * 0.9f, peak);
        Assert.Equal(Vector2.Zero, tiredness.AimDrift);
    }

    [Theory]
    [Trait("Example", "E12")]
    [InlineData(TirednessLevel.Mild)]
    [InlineData(TirednessLevel.Severe)]
    public static void AimDrift_WaveAtAnyOtherLevel_KeepsTheHandOnTheMark(TirednessLevel level)
    {
        var tiredness = Awake.Until(level);
        Awake.PassUntil(tiredness, TirednessPhase.Wave);

        tiredness.Pass(Awake.Tunables.MildWaveSeconds / 2);

        Assert.Equal(Vector2.Zero, tiredness.AimDrift);
    }

    [Fact]
    [Trait("Example", "E12")]
    public static void AimDrift_TwoHeavyWavesRunning_DriftTowardDifferentSides()
    {
        var tiredness = Awake.Until(TirednessLevel.Heavy);
        var sides = new List<Vector2>();
        for (var wave = 0; wave < 2; wave++)
        {
            Awake.PassUntil(tiredness, TirednessPhase.Wave);
            tiredness.Pass(Awake.Tunables.MildWaveSeconds / 2);
            sides.Add(Vector2.Normalize(tiredness.AimDrift));
            Awake.PassUntil(tiredness, TirednessPhase.Clear);
        }

        Assert.True(Vector2.Dot(sides[0], sides[1]) < 0.99f, $"both waves drifted toward {sides[0]}");
    }
}
