using System.Numerics;

namespace WriteOff.Core.Geometry;

/// <summary>An axis-aligned box: its center and its full size along each axis, in metres.</summary>
public readonly record struct Box(Vector3 Center, Vector3 Size);
