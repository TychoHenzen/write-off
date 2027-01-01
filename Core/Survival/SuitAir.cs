using WriteOff.Core.Readouts;

namespace WriteOff.Core.Survival;

/// <summary>The air in the player's suit tanks, which they live on once the station has no oxygen left.</summary>
public sealed class SuitAir(DistressTunables tunables)
{
    private double _usedSeconds;

    /// <summary>How long the player has breathed from the tanks, which a save keeps.</summary>
    public double UsedSeconds
    {
        get => _usedSeconds;
        set => _usedSeconds = value;
    }

    /// <summary>Fraction of the suit's own oxygen reserve still available.</summary>
    public double RemainingFraction => Math.Clamp(1 - (_usedSeconds / tunables.SuitAirSeconds), 0, 1);

    /// <summary>Whether the suit tanks are empty, which is when the distress call comes.</summary>
    public bool Gone => _usedSeconds >= tunables.SuitAirSeconds;

    /// <summary>Whether the suit has reached its configured low-air reserve.</summary>
    public bool Low => _usedSeconds >= tunables.SuitAirSeconds
        * (1 - (TimeSpan.FromMinutes(tunables.SuitAirLowMinutes).TotalHours / tunables.SuitAirHours));

    /// <summary>Whether the player lives on suit air, because <paramref name="station"/> has no oxygen left.</summary>
    public static bool InUse(Supplies station) => station.OxygenKg <= 0;

    /// <summary>
    /// Lets the player breathe for <paramref name="deltaSeconds"/> seconds of play: from <paramref name="station"/>
    /// while it has oxygen, and from the suit tanks once it has none.
    /// </summary>
    public void Breathe(Supplies station, double deltaSeconds)
    {
        if (InUse(station))
        {
            _usedSeconds += deltaSeconds;
        }
    }

    /// <summary>The supplies panel's line for the suit air left, in hours and minutes.</summary>
    public string Readout
    {
        get
        {
            var left = TimeSpan.FromHours(tunables.SuitAirHours * RemainingFraction);
            return Wording.Invariant($"Suit air {(int)left.TotalHours} h {left.Minutes} min left");
        }
    }

    /// <summary>
    /// Drops the suit tanks at once to their last <see cref="DistressTunables.SuitAirLowMinutes"/> minutes while the
    /// player lives on suit air, and does nothing while <paramref name="station"/> has oxygen.
    /// </summary>
    public void DropToLow(Supplies station)
    {
        if (InUse(station))
        {
            var leftHours = TimeSpan.FromMinutes(tunables.SuitAirLowMinutes).TotalHours;
            _usedSeconds = tunables.SuitAirSeconds * (1 - (leftHours / tunables.SuitAirHours));
        }
    }

    /// <summary>Fills the suit tanks again.</summary>
    public void Refill() => _usedSeconds = 0;
}
