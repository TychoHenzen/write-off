using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: the console is cut free of deck 1 and hooked with the grapple. Three notches of the reel pull it
/// in, turning to starboard swings it across, and a throw sends it off along the aim, not to be hooked straight back
/// while the use key is still down.
/// </summary>
public partial class GrappleSmoke : Node
{
    // A second for the tether to settle: it springs at 0.8 swings a second, damped to stop without overshoot.
    private const int SettleFrames = 60;

    private static readonly PartId Console = new("console");

    // In the ship's frame: an eye aft of the console and above it, the console's aft face, and a point to starboard.
    private static readonly Vector3 Eye = new(0, -1.5f, -5);
    private static readonly Vector3 ConsoleFace = new(0, -2.4f, -8.6f);
    private static readonly Vector3 Starboard = new(2, -2, -7);

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    private ToolHand Hand => Bay.Player.Tools.Hand;

    public override async void _Ready()
    {
        var tree = GetTree();
        BaySmoke.Sever(Bay, Bay.Ship.Graph.JointsOf(Console));
        await SmokeChecks.Tap(tree, ToolControls.SelectGrapple);
        await BaySmoke.LookFrom(Bay, Eye, ConsoleFace);
        Input.ActionPress(ToolControls.UseTool);
        await SmokeChecks.PhysicsFrames(tree, 2);
        SmokeChecks.ExpectEqual(Hand.Grapple.Tether?.Part, Console, "the part on the grapple");

        var console = (RigidBody3D)Bay.Ship.BodyOf(Console);
        await ExpectReeledIn(tree, console);
        await ExpectSwung(tree, console);
        await ExpectThrown(tree, console);
        Input.ActionRelease(ToolControls.UseTool);
        SmokeChecks.Pass(this);
    }

    // Three notches take the tether in 1.5 m, and the pull draws the hook after it.
    private async Task ExpectReeledIn(SceneTree tree, RigidBody3D console)
    {
        var before = Hook(console).DistanceTo(Bay.Player.GlobalPosition);
        for (var notch = 0; notch < 3; notch++)
        {
            await SmokeChecks.Tap(tree, ToolControls.ReelIn);
        }

        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        var drawn = before - Hook(console).DistanceTo(Bay.Player.GlobalPosition);
        SmokeChecks.ExpectAbove(drawn, 1, "how far the reel drew the console's hook in, in metres");
    }

    private async Task ExpectSwung(SceneTree tree, RigidBody3D console)
    {
        var before = Bay.Ship.ToLocal(Hook(console)).X;
        Bay.Player.LookAt(Bay.Ship.ToGlobal(Starboard));
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        var swing = Bay.Ship.ToLocal(Hook(console)).X - before;
        SmokeChecks.ExpectAbove(swing, 0.5f, "how far the turn swung the console's hook to starboard, in metres");
    }

    // The throw adds 6 m/s along the aim. Ten frames on, with the use key still down, nothing is hooked again.
    private async Task ExpectThrown(SceneTree tree, RigidBody3D console)
    {
        var aim = -Bay.Player.GlobalBasis.Z.Normalized();
        await SmokeChecks.Tap(tree, ToolControls.ThrowPiece);
        await SmokeChecks.PhysicsFrames(tree, 1);
        SmokeChecks.ExpectAbove(console.LinearVelocity.Dot(aim), 4, "the thrown console's speed along the aim");
        await SmokeChecks.PhysicsFrames(tree, 10);
        SmokeChecks.ExpectEqual(Hand.Grapple.Tether is null, true, "whether the grapple holds nothing after the throw");
    }

    private Vector3 Hook(RigidBody3D console) => console.ToGlobal(Hand.Grapple.Tether!.Anchor.ToGodot());
}
