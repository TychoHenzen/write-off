namespace WriteOff.Core.Shuttle;

/// <summary>Whether the tow beam holds a wreck.</summary>
public enum TowState
{
    /// <summary>The beam holds nothing.</summary>
    Free,

    /// <summary>The beam is locked on a wreck and pulls it.</summary>
    Locked,
}
