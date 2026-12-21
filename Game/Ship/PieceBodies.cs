using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Common;

namespace WriteOff.Game.Ship;

/// <summary>The rigid bodies of free pieces: a new one for a piece that splits off, and its mass and motion.</summary>
public static class PieceBodies
{
    // What a hit lands on is read from the engine's contacts, a flat touch of two boxes giving four of them at most.
    private const int ContactsKept = 8;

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
    /// The rigid body that carries <paramref name="part"/>, a free piece, awake: a sleeping body takes no force.
    /// </summary>
    public static RigidBody3D Woken(ShipBodies bodies, PartId part)
    {
        var body = (RigidBody3D)bodies.Of(part);
        bodies.Free.Wake(body);
        return body;
    }

    /// <summary>Where the centre of mass of <paramref name="body"/> is, in world space.</summary>
    public static Vector3 CenterOf(RigidBody3D body) => body.GlobalTransform * body.CenterOfMass;

    /// <summary>Where the centre of mass of <paramref name="body"/> is, in <paramref name="frame"/>'s frame.</summary>
    public static Vector3 CenterIn(Node3D frame, RigidBody3D body) => frame.ToLocal(CenterOf(body));

    /// <summary>
    /// A rigid body placed where <paramref name="from"/> is, so part nodes moved onto it keep their place. Its centre
    /// of mass is set by hand, from the parts' masses rather than from the shapes' volumes. It bumps into the bay's
    /// invisible fence as well as into everything solid, so it cannot drift off into space.
    /// </summary>
    public static RigidBody3D Create(CollisionObject3D from) => new RigidBody3D
    {
        Name = "Piece",
        Transform = from.Transform,
        CenterOfMassMode = RigidBody3D.CenterOfMassModeEnum.Custom,
        CollisionMask = PhysicsLayers.Solid | PhysicsLayers.Fence,
        MaxContactsReported = ContactsKept,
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
