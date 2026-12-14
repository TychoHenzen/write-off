using System.Numerics;

namespace WriteOff.Core.Ring;

/// <summary>A generated wreck adrift in the ring, read from <c>Data/ring.json</c>.</summary>
public sealed record WreckSpot
{
    /// <summary>The seed the generator builds the wreck from.</summary>
    public required int Seed { get; init; }

    /// <summary>Where the wreck's middle sits, in metres from the ring's origin.</summary>
    public required Vector3 Position { get; init; }

    /// <summary>How far the wreck is turned about the ring's up axis, in radians.</summary>
    public required float Turn { get; init; }

    /// <summary>How fast the wreck tumbles when the ring is built, in rad/s about each axis.</summary>
    public required Vector3 Spin { get; init; }
}
