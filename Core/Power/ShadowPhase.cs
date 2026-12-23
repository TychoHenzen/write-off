namespace WriteOff.Core.Power;

/// <summary>Where the station is in its orbit, and whether it has power there.</summary>
public enum ShadowPhase
{
    /// <summary>The sun lights the bay and the solar panels feed the station.</summary>
    Sunlit,

    /// <summary>In the planet's shadow, with power for the floodlights.</summary>
    Powered,

    /// <summary>In the planet's shadow with the power run out, so the floodlights are off.</summary>
    Dark,
}
