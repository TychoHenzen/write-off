namespace WriteOff.Core.Survival;

/// <summary>Where the player is in a tiredness wave.</summary>
public enum TirednessPhase
{
    /// <summary>No wave is coming yet.</summary>
    Clear,

    /// <summary>A wave is a few seconds away: the view softens and the player yawns.</summary>
    Announced,

    /// <summary>The wave is on.</summary>
    Wave,
}
