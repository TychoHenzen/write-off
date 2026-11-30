using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Common;

namespace WriteOff.Game.Ship;

/// <summary>Where a body's centre of mass was, in world space, and how the body moved.</summary>
/// <param name="Center">The centre of mass in world space.</param>
/// <param name="Motion">The velocity of that centre, and the spin about it.</param>
public readonly record struct BodyState(Vector3 Center, BodyMotion Motion);

/// <summary>The rigid bodies of free pieces: a new one for a piece that splits off, and its mass and motion.</summary>
public static class PieceBodies
{
    /// <summary>How <paramref name="body"/> moves now. The clamped ship stands still.</summary>
    public static BodyState StateOf(CollisionObject3D body)
    {
        if (body is not RigidBody3D rigid)
        {
            return new BodyState(body.GlobalPosition, default);
        }

        var motion = new BodyMotion(rigid.LinearVelocity.ToNumerics(), rigid.AngularVelocity.ToNumerics());
        return new BodyState(rigid.GlobalTransform * rigid.CenterOfMass, motion);
    }

    /// <summary>
    /// A rigid body placed where <paramref name="from"/> is, so part nodes moved onto it keep their place. Its centre
    /// of mass is set by hand, from the parts' masses rather than from the shapes' volumes.
    /// </summary>
    public static RigidBody3D Create(CollisionObject3D from) => new RigidBody3D
    {
        Name = "Piece",
        Transform = from.Transform,
        CenterOfMassMode = RigidBody3D.CenterOfMassModeEnum.Custom,
    };

    /// <summary>
    /// Gives <paramref name="body"/> the mass and centre of <paramref name="piece"/>, and the velocity its new centre
    /// had as a point of the body described by <paramref name="before"/>.
    /// </summary>
    public static void Settle(RigidBody3D body, Piece piece, BodyState before)
    {
        body.Mass = (float)piece.Mass;
        body.CenterOfMass = piece.CenterOfMass.ToGodot();
        var center = (body.GlobalTransform * body.CenterOfMass).ToNumerics();
        var motion = before.Motion.CarriedTo(before.Center.ToNumerics(), center);
        body.LinearVelocity = motion.Linear.ToGodot();
        body.AngularVelocity = motion.Angular.ToGodot();
    }
}
