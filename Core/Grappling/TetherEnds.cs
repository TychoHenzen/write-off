using System.Numerics;

namespace WriteOff.Core.Grappling;

/// <summary>Where both ends of the tether are this tick, and how fast they move, in the world's frame.</summary>
public sealed record TetherEnds
{
    /// <summary>The suit's hand, where the tether starts.</summary>
    public required Vector3 Hand { get; init; }

    /// <summary>The way the crosshair points, as a unit vector.</summary>
    public required Vector3 Aim { get; init; }

    public required Vector3 HandVelocity { get; init; }

    /// <summary>The hook, at its anchor on the piece.</summary>
    public required Vector3 Hook { get; init; }

    /// <summary>The velocity of the piece's point under the hook, its spin included.</summary>
    public required Vector3 HookVelocity { get; init; }
}
