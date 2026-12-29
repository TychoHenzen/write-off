using WriteOff.Core.Survival;
using Xunit;

namespace WriteOff.UnitTests.Support;

/// <summary>Players who stay awake for as long as a test needs, on the real <c>Data/tiredness.json</c>.</summary>
internal static class Awake
{
    /// <summary>The length of one tick of <see cref="PassUntil"/>, in seconds.</summary>
    public const double Tick = 0.1;

    public static TirednessTunables Tunables { get; } = DataFile.Load<TirednessTunables>("tiredness.json");

    /// <summary>A player who stays awake, a second at a time, until tiredness is at <paramref name="level"/>.</summary>
    public static Tiredness Until(TirednessLevel level)
    {
        var tiredness = new Tiredness(Tunables);
        for (var seconds = 0; tiredness.Level != level; seconds++)
        {
            Assert.True(seconds < 2 * 3600, $"two hours of play should reach {level} tiredness");
            tiredness.Pass(1);
        }

        return tiredness;
    }

    /// <summary>
    /// How many seconds of play it takes a player who works the use key as <paramref name="key"/> says, second by
    /// second, to reach <paramref name="level"/>.
    /// </summary>
    public static double SecondsTo(TirednessLevel level, UseKeyState key)
    {
        var tiredness = new Tiredness(Tunables);
        var seconds = 0.0;
        for (; tiredness.Level != level; seconds++)
        {
            Assert.True(seconds < 2 * 3600, $"two hours of play should reach {level} tiredness");
            tiredness.UseKey(key);
            tiredness.Pass(1);
        }

        return seconds;
    }

    /// <summary>
    /// The level of a player with <paramref name="wellbeing"/> who has just slept and stays awake for
    /// <paramref name="seconds"/> seconds, a second at a time, without using a tool.
    /// </summary>
    public static TirednessLevel LevelAfter(Wellbeing wellbeing, int seconds)
    {
        var tiredness = new Tiredness(Tunables) { Wellbeing = wellbeing };
        for (var second = 0; second < seconds; second++)
        {
            tiredness.Pass(1);
        }

        return tiredness.Level;
    }

    /// <summary>Lets time pass in ticks until the wave is in <paramref name="phase"/>, and returns how long.</summary>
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
