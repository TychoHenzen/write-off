using System.Numerics;

namespace WriteOff.Core.Eva;

/// <summary>
/// The suit controls for one physics tick. Axes follow Godot's convention: +X right, +Y up, -Z forward.
/// </summary>
public readonly record struct EvaInput
{
    /// <summary>Thrust along each local axis, each component from -1 to 1.</summary>
    public Vector3 Thrust { get; init; }

    /// <summary>Roll input from -1 (roll left) to 1 (roll right).</summary>
    public float Roll { get; init; }

    /// <summary>Mouse travel since the last tick, in pixels. +X is right, +Y is down.</summary>
    public Vector2 Look { get; init; }

    /// <summary>Whether the brake is held. Braking overrides thrust.</summary>
    public bool Brake { get; init; }
}
