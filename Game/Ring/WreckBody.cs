using Godot;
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

    /// <summary>What a crushed part is drawn with.</summary>
    public Material Crushed { get; init; } = null!;

    /// <summary>The share of its thickness that a crushed part keeps.</summary>
    public float Thickness { get; init; }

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

    private void Strike(PhysicsDirectBodyState3D state, int contact)
    {
        var normal = state.GetContactLocalNormal(contact);
        var closing = _before - state.GetContactColliderVelocityAtPosition(contact);
        var point = ToLocal(state.GetContactLocalPosition(contact));
        foreach (var part in Damage.Hit(point.ToNumerics(), Mathf.Abs(closing.Dot(normal))))
        {
            Flatten(part, GlobalBasis.Inverse() * normal);
        }
    }

    // The part is pressed flat along the way it was hit, about its own middle, and drawn charred over the ice and soot
    // the ring left on it.
    private void Flatten(WreckPart part, Vector3 normal)
    {
        var slack = 1 - Thickness;
        var flat = new Basis(
            Vector3.Right - (slack * normal.X * normal),
            Vector3.Up - (slack * normal.Y * normal),
            Vector3.Back - (slack * normal.Z * normal));
        var middle = part.Space.Center.ToGodot();
        var mesh = PartNodes.MeshOf(this, part.Id);
        mesh.Transform = new Transform3D(flat, middle - (flat * middle));
        mesh.MaterialOverride = Crushed;
        mesh.MaterialOverlay = null;
    }
}
