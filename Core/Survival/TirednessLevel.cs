namespace WriteOff.Core.Survival;

/// <summary>How tired the player is, which sets how hard a wave hits.</summary>
public enum TirednessLevel
{
    /// <summary>The player has not been awake long enough to tire.</summary>
    Rested,

    /// <summary>Waves make the controls go sluggish.</summary>
    Mild,
}
