using System.Numerics;
using WriteOff.Core.Ring;

namespace WriteOff.Core.Story;

/// <summary>A place in the ring where the world sets a wreck that holds fragments, before it knows its ship.</summary>
public sealed record HostSpot
{
    /// <summary>Where the wreck's middle sits, in metres from the ring's origin.</summary>
    public required Vector3 Position { get; init; }

    /// <summary>How far the wreck is turned about the ring's up axis, in radians.</summary>
    public required float Turn { get; init; }

    /// <summary>How fast the wreck tumbles, in rad/s about each axis.</summary>
    public required Vector3 Spin { get; init; }

    /// <summary>The wreck of <paramref name="seed"/> at this spot.</summary>
    public WreckSpot Of(int seed) => new() { Seed = seed, Position = Position, Turn = Turn, Spin = Spin };
}
