using WriteOff.Core.Survival;

namespace WriteOff.Core.Saves;

/// <summary>The station and the player's body on the day of a save.</summary>
public sealed record SavedStation
{
    /// <summary>The day, with the stores, the credits and the sorted stock in store.</summary>
    public required StationDay Day { get; init; }

    public required TirednessState Tired { get; init; }

    /// <summary>How long the player has breathed from their suit tanks, in seconds of play.</summary>
    public required double SuitAirSeconds { get; init; }
}
