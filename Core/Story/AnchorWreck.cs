using WriteOff.Core.Ring;

namespace WriteOff.Core.Story;

/// <summary>A hand-placed ship that carries the key fragments of a thread, and the place the story calls it.</summary>
public sealed record AnchorWreck
{
    public required string Id { get; init; }

    /// <summary>What the ring map calls the place once a fragment names it.</summary>
    public required string Name { get; init; }

    /// <summary>Where the ship lies in the ring, and the seed it is built from.</summary>
    public required WreckSpot Spot { get; init; }
}
