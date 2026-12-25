using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>One seed of the batch preview: its ship and the words that describe it.</summary>
public sealed record BatchEntry(int Seed, string Label)
{
    /// <summary>The ship the berth would dock for the seed, or null when the seed gave none.</summary>
    public ShipDefinition? Ship { get; init; }

    /// <summary>The role of the ship, or null when the seed gave none.</summary>
    public ShipRole? Role { get; init; }

    /// <summary>Whether the seed gave no ship, so that it has none to show or dock.</summary>
    public bool Failed => Ship is null;
}
