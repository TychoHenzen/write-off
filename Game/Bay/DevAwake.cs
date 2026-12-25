using WriteOff.Core.Survival;

namespace WriteOff.Game.Bay;

/// <summary>
/// What the <c>dev_awake_N</c> inputs of <see cref="WellbeingDevKeys"/> do: the player sleeps, then stays awake for N
/// seconds, a second at a time through <see cref="Tiredness.Pass"/>, at the pace their food, water and morale give.
/// Nothing sets the tiredness directly, so the pace of the stores and morale counts.
/// </summary>
internal static class DevAwake
{
    /// <summary>
    /// Lets a freshly slept player stay awake for <paramref name="seconds"/>. A player who is mildly tired or worse
    /// then moves on to the next wave's announcement without a change of level, so a frame lands in a blurred wave. A
    /// rested player is left as is.
    /// </summary>
    public static void Stay(StationStores stores, TirednessTunables tunables, int seconds)
    {
        var tiredness = stores.Tired.Tiredness;
        tiredness.Wellbeing = Wellbeing.On(stores.Today);
        tiredness.Rest();
        for (var second = 0; second < seconds; second++)
        {
            tiredness.Pass(1);
        }

        if (tiredness.Level != TirednessLevel.Rested)
        {
            tiredness.State = tiredness.State with { WaveSeconds = Announcement(tunables, tiredness.State) };
        }
    }

    // The wave seconds at which the next announcement starts. Wave seconds count from where mild tiredness starts, and
    // the schedule counts from the unshifted start, so one offset takes it there and back.
    private static double Announcement(TirednessTunables tunables, TirednessState state) =>
        WaveSchedule.NextAnnouncement(tunables, tunables.MildAfterSeconds + state.WaveSeconds)
        - tunables.MildAfterSeconds;
}
