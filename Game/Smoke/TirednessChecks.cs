using System;
using WriteOff.Core.Survival;

namespace WriteOff.Game.Smoke;

/// <summary>What the scripted checks of tiredness share: where in the waves they put the player.</summary>
public static class TirednessChecks
{
    /// <summary>
    /// How long the player has been awake, in seconds, <paramref name="into"/> seconds into the first wave that comes
    /// after <paramref name="after"/> seconds awake.
    /// </summary>
    public static double WaveAt(TirednessTunables tunables, double after, double into) =>
        WaveSchedule.NextAnnouncement(tunables, after) + tunables.AnnounceSeconds + into;

    /// <summary>
    /// How long the player has been awake, in seconds, at the peak of the first heavy wave that drifts the hand
    /// sideways. A slice line runs up the view, so it follows only the sideways part of the drift.
    /// </summary>
    /// <exception cref="InvalidOperationException">No heavy wave drifts the hand sideways.</exception>
    public static double SidewaysPeak(TirednessTunables tunables)
    {
        var sideways = tunables.HeavyDriftRadians / 2;
        var after = tunables.HeavyAfterSeconds;
        while (after < tunables.SevereAfterSeconds)
        {
            var seconds = WaveAt(tunables, after, tunables.MildWaveSeconds / 2);
            var tiredness = new Tiredness(tunables);
            tiredness.Pass(seconds);
            if (tiredness.Level == TirednessLevel.Heavy && Math.Abs(tiredness.AimDrift.X) > sideways)
            {
                return seconds;
            }

            after = WaveSchedule.NextAnnouncement(tunables, after + 1);
        }

        throw new InvalidOperationException("SMOKE FAILED: no heavy wave drifts the hand sideways");
    }
}
