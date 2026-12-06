using System.Numerics;

namespace WriteOff.Core.Eva;

/// <summary>The player's orientation, velocity (m/s, world space) and roll. Position stays with the engine.</summary>
public readonly record struct EvaPose(Quaternion Orientation, Vector3 Velocity)
{
    /// <summary>How fast the player is rolling about their own forward axis, in rad/s. Positive rolls right.</summary>
    public float RollRate { get; init; }
}
