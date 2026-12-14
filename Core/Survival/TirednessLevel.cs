namespace WriteOff.Core.Survival;

/// <summary>How tired the player is, which sets how hard a wave hits.</summary>
public enum TirednessLevel
{
    /// <summary>The player has not been awake long enough to tire.</summary>
    Rested,

    /// <summary>Waves make the controls go sluggish.</summary>
    Mild,

    /// <summary>Waves make the player's hand drift off the mark while they hold a tool.</summary>
    Heavy,

    /// <summary>Waves make the player doze off, so the held tool stays as it was.</summary>
    Severe,
}
