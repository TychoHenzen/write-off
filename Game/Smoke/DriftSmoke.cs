using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: deck 1 is cut free with its console and set drifting and spinning. Then the console's bolts are
/// cut. Each half's centre of mass must go on at the velocity that point had before the cut, measured from how far
/// the bodies move each frame, and both halves keep the spin.
/// </summary>
public partial class DriftSmoke : Node
{
    private const float Tolerance = 0.01f;

    private static readonly PartId Deck = new("deck-1");
    private static readonly PartId Console = new("console");
    // Deck 1's ends sit 2 cm inside the posts of rings 1 and 2, so it rises, pitches and rolls but does not yaw: a yaw
    // swings its corners into the posts within a few frames, and the knock would change the velocities measured here.
    private static readonly Vector3 Drift = new(0, 0.5f, 0);
    private static readonly Vector3 Spin = new(0.08f, 0, 0.02f);

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        CutAll(Bay.Ship.Graph.JointsOf(Deck).Where(FrameAt));
        var whole = (RigidBody3D)Bay.Ship.BodyOf(Deck);
        await SmokeChecks.PhysicsFrames(tree, 2);
        whole.LinearVelocity = Drift;
        whole.AngularVelocity = Spin;
        await SmokeChecks.PhysicsFrames(tree, 2);
        var before = await Track(whole);

        CutAll(Bay.Ship.Graph.JointsOf(Console));
        var console = (RigidBody3D)Bay.Ship.BodyOf(Console);
        SmokeChecks.ExpectEqual(console == whole, false, "the console on the deck's body after its bolts are cut");
        await SmokeChecks.PhysicsFrames(tree, 1);
        Expect(console, before, await Track(console), "the console");
        Expect(whole, before, await Track(whole), "the deck");
        SmokeChecks.Pass(this);
    }

    // The two halves' velocities, as points of the body that held both, against the velocity each centre moves at.
    private static void Expect(RigidBody3D half, Transform3D[] before, Transform3D[] after, string name)
    {
        var center = half.CenterOfMass;
        var drift = Velocity(after, center) - Velocity(before, center);
        SmokeChecks.ExpectBelow(drift.Length(), Tolerance, $"the change in {name}'s velocity at the cut");
        SmokeChecks.ExpectBelow((half.AngularVelocity - Spin).Length(), Tolerance, $"the change in {name}'s spin");
    }

    private static Vector3 Velocity(Transform3D[] frames, Vector3 local) =>
        ((frames[1] * local) - (frames[0] * local)) * Engine.PhysicsTicksPerSecond;

    private void CutAll(IEnumerable<Joint> joints)
    {
        foreach (var joint in joints.ToList())
        {
            Bay.Ship.Apply(Severing.Sever(Bay.Ship.Graph, joint.Id, 0));
        }
    }

    private bool FrameAt(Joint joint) =>
        Bay.Ship.Graph.Part(joint.A == Deck ? joint.B : joint.A).Kind == PartKind.Frame;

    private async Task<Transform3D[]> Track(Node3D body)
    {
        var first = body.GlobalTransform;
        await SmokeChecks.PhysicsFrames(GetTree(), 1);
        return [first, body.GlobalTransform];
    }
}
