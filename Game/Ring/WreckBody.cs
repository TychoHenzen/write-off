using Godot;
using WriteOff.Core.Field;
using WriteOff.Core.Ships;
using WriteOff.Core.Shuttle;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Ring;

/// <summary>
/// A generated hauler adrift in the ring: one body of all its parts, which tumbles about its middle until the tow beam
/// stops it. A hard hit crushes the parts near it, which <see cref="Damage"/> counts and the body shows flattened.
/// </summary>
public partial class WreckBody : RigidBody3D
{
    private const int ContactsKept = 8;

    private Vector3 _before;

    /// <summary>The seed the wreck's hauler was generated from.</summary>
    public int Seed { get; init; }

    /// <summary>What hits have done to the wreck: which parts are crushed and what it is worth now.</summary>
    public WreckDamage Damage { get; init; } = null!;

    /// <summary>The valuable parts left to cut off in the field, or null for a wreck the beam can tow.</summary>
    public FieldStrip? Strip { get; init; }

    /// <summary>How the wreck shows its crushed parts, which the hull in the berth shows again.</summary>
    public CrushedLook Look { get; init; } = null!;

    /// <summary>Where the wreck's middle is, in the world.</summary>
    public Vector3 Middle => ToGlobal(CenterOfMass);

    // The middle is the centre of mass, which the engine takes from the body only once the mode says so, so the mode is
    // set before whoever builds the body names the middle.
    public WreckBody()
    {
        CanSleep = false;
        ContactMonitor = true;
        MaxContactsReported = ContactsKept;
        CollisionMask = PhysicsLayers.Solid | PhysicsLayers.Grain;
        CenterOfMassMode = CenterOfMassModeEnum.Custom;
    }

    /// <summary>Takes the part <paramref name="part"/> off the wreck: its shape and its mesh leave the body.</summary>
    public void Cut(string part)
    {
        GetNode(part).QueueFree();
        PartNodes.MeshOf(this, new PartId(part)).QueueFree();
    }

    /// <summary>
    /// The jaws have the wreck: it stops tumbling and drifting, leaves the ring's collisions so nothing it passes
    /// pushes it or is pushed by it, and moves only as its transform is set.
    /// </summary>
    public void Hold()
    {
        LinearVelocity = Vector3.Zero;
        AngularVelocity = Vector3.Zero;
        CollisionLayer = 0;
        CollisionMask = 0;
        FreezeMode = FreezeModeEnum.Kinematic;
        Freeze = true;
    }

    // The contacts are those of the step that just ran, and the velocity is already what the hit left, so the speed
    // of the hit is what the step took off the velocity of the step before.
    public override void _IntegrateForces(PhysicsDirectBodyState3D state)
    {
        for (var contact = 0; contact < state.GetContactCount(); contact++)
        {
            Strike(state, contact);
        }

        _before = state.LinearVelocity;
    }

    /// <summary>
    /// A hit of <paramref name="speed"/> m/s at <paramref name="point"/> along <paramref name="normal"/>, both in the
    /// body's frame: <see cref="Damage"/> counts what it crushes and the body shows those parts flat.
    /// </summary>
    public void Hit(Vector3 point, Vector3 normal, float speed)
    {
        foreach (var part in Damage.Hit(point.ToNumerics(), speed))
        {
            Look.Flatten(this, part, normal);
        }
    }

    private void Strike(PhysicsDirectBodyState3D state, int contact)
    {
        var normal = state.GetContactLocalNormal(contact);
        var closing = _before - state.GetContactColliderVelocityAtPosition(contact);
        var point = ToLocal(state.GetContactLocalPosition(contact));
        Hit(point, GlobalBasis.Inverse() * normal, Mathf.Abs(closing.Dot(normal)));
    }
}
