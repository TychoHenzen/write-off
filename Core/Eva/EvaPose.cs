using System.Numerics;

namespace WriteOff.Core.Eva;

/// <summary>The player's orientation and velocity (m/s, world space). Position stays with the engine.</summary>
public readonly record struct EvaPose(Quaternion Orientation, Vector3 Velocity);
