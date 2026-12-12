namespace WriteOff.Core.Shuttle;

/// <summary>Where the shuttle is and whether the player is aboard.</summary>
public enum ShuttleState
{
    /// <summary>On its pad in the bay, with the player outside in the suit.</summary>
    Parked,

    /// <summary>On its pad in the bay, with the player in the cockpit.</summary>
    Boarded,

    /// <summary>Out in the ring, with the player in the cockpit.</summary>
    Flying,
}
