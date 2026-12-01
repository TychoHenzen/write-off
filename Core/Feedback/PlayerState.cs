using System.Numerics;

namespace WriteOff.Core.Feedback;

/// <summary>Where the player was, how they moved, where they faced and what they held when the form opened.</summary>
public sealed record PlayerState
{
    /// <summary>The player's position in world space, in metres.</summary>
    public required Vector3 Position { get; init; }

    /// <summary>The player's velocity in world space, in metres per second.</summary>
    public required Vector3 Velocity { get; init; }

    /// <summary>The way the player faced, as a unit vector in world space.</summary>
    public required Vector3 Facing { get; init; }

    /// <summary>The tool panel's text: the tool in hand and its readings.</summary>
    public required string Tool { get; init; }
}
