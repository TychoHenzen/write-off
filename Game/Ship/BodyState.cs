using Godot;
using WriteOff.Core.Ships;

namespace WriteOff.Game.Ship;

/// <summary>Where a body's centre of mass was, in world space, and how the body moved.</summary>
/// <param name="Center">The centre of mass in world space.</param>
/// <param name="Motion">The velocity of that centre, and the spin about it.</param>
public readonly record struct BodyState(Vector3 Center, BodyMotion Motion);
