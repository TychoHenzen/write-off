using System.Numerics;

namespace WriteOff.Core.Bay;

/// <summary>Where a loose piece's centre of mass is, in metres, and its velocity, in m/s, in one frame.</summary>
public readonly record struct PieceMotion(Vector3 Center, Vector3 Velocity);
