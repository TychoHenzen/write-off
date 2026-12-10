using Godot;

namespace WriteOff.Game.Ship;

/// <summary>A direction out from a cable's middle line, square to it, and its angle around it in radians.</summary>
internal readonly record struct Spoke(float Angle, Vector3 Outward);
