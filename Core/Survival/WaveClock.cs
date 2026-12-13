namespace WriteOff.Core.Survival;

/// <summary>
/// Where a player who has been awake for <paramref name="awakeSeconds"/> seconds is in the cycle of waves: some
/// seconds clear, then the announcement, then the wave, and round again. The first cycle starts when mild tiredness
/// does.
/// </summary>
internal readonly struct WaveClock(TirednessTunables tunables, double awakeSeconds)
{
    private double WaveStart => tunables.MildClearSeconds + tunables.AnnounceSeconds;

    private double Cycle => WaveStart + tunables.MildWaveSeconds;

    private double IntoCycle => (awakeSeconds - tunables.MildAfterSeconds) % Cycle;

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

    /// <summary>How far through the announcement the player is, from 0 to 1, and 0 while no wave is announced.</summary>
    public double Announced => Phase == TirednessPhase.Announced
        ? (IntoCycle - tunables.MildClearSeconds) / tunables.AnnounceSeconds
        : 0;

    /// <summary>How far through the wave the player is, from 0 to 1, and 0 while no wave is on.</summary>
    public double Waved => Phase == TirednessPhase.Wave ? (IntoCycle - WaveStart) / tunables.MildWaveSeconds : 0;

    /// <summary>How many waves the player has been through since mild tiredness began.</summary>
    public double WavesGone => Math.Floor((awakeSeconds - tunables.MildAfterSeconds) / Cycle);
}
