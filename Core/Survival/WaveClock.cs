using System.Numerics;

namespace WriteOff.Core.Survival;

/// <summary>
/// Where a player whom mild tiredness has had for <paramref name="waveSeconds"/> seconds is in the cycle of waves: some
/// seconds clear, then the announcement, then the wave, and round again. The first cycle starts when mild tiredness
/// does, and the clock runs at the pace of play, whatever the player's work has done to their tiredness.
/// </summary>
internal readonly struct WaveClock(TirednessTunables tunables, double waveSeconds)
{
    private static readonly double GoldenAngle = Math.PI * (3 - Math.Sqrt(5));

    private double WaveStart => tunables.MildClearSeconds + tunables.AnnounceSeconds;

    private double Cycle => WaveStart + tunables.MildWaveSeconds;

    private double IntoCycle => waveSeconds % Cycle;

    /// <summary>Where the player is in a wave: nothing coming, a wave announced, or the wave itself.</summary>
    public TirednessPhase Phase
    {
        get
        {
            if (IntoCycle < tunables.MildClearSeconds)
            {
                return TirednessPhase.Clear;
            }

            return IntoCycle < WaveStart ? TirednessPhase.Announced : TirednessPhase.Wave;
        }
    }

    /// <summary>How far through the announcement the player is, from 0 to 1, and 0 while none is on.</summary>
    public double Announced => Phase == TirednessPhase.Announced
        ? (IntoCycle - tunables.MildClearSeconds) / tunables.AnnounceSeconds
        : 0;

    /// <summary>How far through the wave the player is, from 0 to 1, and 0 while no wave is on.</summary>
    public double Waved => Phase == TirednessPhase.Wave ? (IntoCycle - WaveStart) / tunables.MildWaveSeconds : 0;

    /// <summary>
    /// How far the wave has taken the player's hand off the mark, as yaw in x and pitch in y, in radians: away and back
    /// by the end of the wave, toward a different side each wave, and none while no wave is on.
    /// </summary>
    public Vector2 Drift
    {
        get
        {
            var away = tunables.HeavyDriftRadians * Math.Sin(Math.PI * Waved);
            var side = Math.Floor(waveSeconds / Cycle) * GoldenAngle;
            return new Vector2((float)(away * Math.Cos(side)), (float)(away * Math.Sin(side)));
        }
    }
}
