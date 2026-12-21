namespace WriteOff.Core.Survival;

/// <summary>When the waves of tiredness come, worked out from the tunables alone.</summary>
public static class WaveSchedule
{
    /// <summary>
    /// How long the player has been awake, in seconds, when the first wave that is announced at or after
    /// <paramref name="afterSeconds"/> awake starts to be announced.
    /// </summary>
    public static double NextAnnouncement(TirednessTunables tunables, double afterSeconds)
    {
        var cycle = tunables.MildClearSeconds + tunables.AnnounceSeconds + tunables.MildWaveSeconds;
        var announced = tunables.MildAfterSeconds + tunables.MildClearSeconds;
        var cycles = Math.Max(0, Math.Ceiling((afterSeconds - announced) / cycle));
        return announced + (cycles * cycle);
    }
}
