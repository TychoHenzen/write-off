using System.Linq;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.Game.Bay;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check on the generated hauler: the player cuts the bolt of a port hull plate that closes a room holding
/// air. The air throws the player away at the blast speed, rushes out of the hole in a jet, and tears the plate and the
/// nearest crate out through it. A second cut into the emptied room does nothing.
/// </summary>
public partial class BlowoutSmoke : Node
{
    // 1.5 s with the lance on a bolt, at 60 physics frames a second, with a few frames to spare.
    private const int LanceBoltFrames = 95;
    private const int TwoSecondsFrames = 120;

    // ASSUMPTION: the check starts the player 2 m beyond the hull, in reach of a cut but outside the room, where the
    // blast reaches him as well as the room does (#146: within 3 m of the cut).
    private static readonly Vector3 Eye = new(-6.651f, -1.653f, -3.348f);
    private static readonly Vector3 Wall = new(-5.05f, -2.3f, -2.2f);
    private static readonly Vector3 PlateBolt = new(-4.95f, -2.4f, -2.608333f);

    // The hull plate and the crate nearest it, and a plate of the starboard side of the same room.
    private static readonly PartId Plate = new("cargo3-hull-port-1");
    private static readonly PartId Crate = new("cargo3-crate-2");
    private static readonly PartId Starboard = new("cargo3-hull-starboard-1");

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        BaySmoke.StripSkin(Bay);
        await SmokeChecks.Tap(tree, ToolControls.SelectCutter);
        await SmokeChecks.Tap(tree, ToolControls.SwitchCutterMode);
        SmokeChecks.ExpectBelow(Mathf.Abs(Eye.DistanceTo(PlateBolt) - 2), 0.01f,
            "the player's distance from the room bolt");
        await BaySmoke.LookFrom(Bay, Eye, Wall);
        BaySmoke.ExpectTarget(Bay, PlateBolt);
        SmokeChecks.ExpectBelow(Bay.Player.Velocity.Length(), 0.1f, "the player's speed before the cut");

        await SmokeChecks.Hold(tree, ToolControls.UseTool, LanceBoltFrames);
        SmokeChecks.ExpectEqual(BaySmoke.JointAt(Bay, PlateBolt), null, "the plate's bolt after the lance");
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Stored.Health, 80.0, "the player's health after the blowout");
        ExpectThrown();
        SmokeChecks.ExpectEqual(Jets().Count(jet => jet.Air.Emitting), 1, "the jets rushing out right after the cut");

        await SmokeChecks.PhysicsFrames(tree, TwoSecondsFrames);
        SmokeChecks.ExpectBelow(CenterOf(Crate).X, -5.5f, "where the crate is, in the ship's frame, 2 s after the cut");
        SmokeChecks.ExpectBelow(CenterOf(Plate).X, -5.5f, "where the plate is, in the ship's frame, 2 s after the cut");
        SmokeChecks.ExpectEqual(Bay.Ship.Bodies.Of(Crate) is RigidBody3D, true, "whether the crate is a loose piece");

        var speed = Bay.Player.Velocity;
        CutAgain();
        SmokeChecks.ExpectEqual(Jets().Count(jet => jet.Air.Emitting), 0, "the jets of air after a second cut");
        SmokeChecks.ExpectEqual(Bay.Player.Velocity, speed, "the player's velocity after a second cut");
        SmokeChecks.Pass(this);
    }

    // The blast throws the player outward, away from the hull, at the blast speed from Data/hazards.json.
    private void ExpectThrown()
    {
        var velocity = Bay.Player.Velocity;
        SmokeChecks.ExpectBelow(Mathf.Abs(velocity.Length() - Bay.Ship.Hazards.BlastSpeed), 0.5f, "the player's speed");
        SmokeChecks.ExpectBelow(velocity.X, -1, "the player's speed along the ship's x axis, away from the port hull");
    }

    // Cuts one joint of a plate of the same room, which is now empty, as if a tool had.
    private void CutAgain()
    {
        var joint = Bay.Ship.Graph.JointsOf(Starboard)[0];
        var cut = Severing.Sever(Bay.Ship.Graph, joint.Id, 0);
        SmokeChecks.ExpectEqual(cut.BlewOut, false, "whether a second cut into the emptied room blew out");
        Bay.Ship.Apply(cut);
    }

    private Vector3 CenterOf(PartId part) => PieceBodies.CenterIn(Bay.Ship, (RigidBody3D)Bay.Ship.Bodies.Of(part));

    private System.Collections.Generic.IEnumerable<BlowoutJet> Jets() =>
        CutEffects.Of(Bay.Ship).GetChildren().OfType<BlowoutJet>();
}
