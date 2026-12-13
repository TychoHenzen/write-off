using WriteOff.Core.Survival;
using Xunit;

namespace WriteOff.UnitTests.Support;

/// <summary>Players who stay awake for as long as a test needs, on the real <c>Data/tiredness.json</c>.</summary>
internal static class Awake
{
    /// <summary>The length of one tick of <see cref="PassUntil"/>, in seconds.</summary>
    public const double Tick = 0.1;

    public static TirednessTunables Tunables { get; } = DataFile.Load<TirednessTunables>("tiredness.json");

    /// <summary>A player who stays awake, a minute at a time, until tiredness reaches <paramref name="level"/>.</summary>
    public static Tiredness Until(TirednessLevel level)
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
    public static double PassUntil(Tiredness tiredness, TirednessPhase phase)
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
