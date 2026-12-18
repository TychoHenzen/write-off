using System.Collections.Generic;
using Godot;
using WriteOff.Core.Ships;

namespace WriteOff.Game.Ship;

/// <summary>A touch that began in the last physics step: a free piece and what it ran into.</summary>
/// <param name="Piece">The free piece's body.</param>
/// <param name="Other">What it touched.</param>
/// <param name="Parts">The parts at the touch: the piece's, and the one <paramref name="Other"/> carries there.</param>
/// <param name="Normal">The unit vector from the piece towards <paramref name="Other"/>, along the push.</param>
/// <param name="OtherVelocity">How fast <paramref name="Other"/> moves at the touch, in m/s, after the step.</param>
public sealed record PieceContact(
    RigidBody3D Piece,
    CollisionObject3D Other,
    IReadOnlyList<PartId> Parts,
    Vector3 Normal,
    Vector3 OtherVelocity);
