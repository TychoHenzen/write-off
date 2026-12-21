using Godot;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.Game.Bay;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check that a player's own throw wears parts: the wall panel panel-port-1a, cut free, hooked with the
/// grapple and thrown at the console, takes points off the console and off itself. The speed of the throw depends on
/// the pull before it, so the check asks for some wear and not for a number of points.
/// </summary>
public partial class KnockGrappleSmoke : Node
{
    // Two thirds of a second for the panel to cross the gap and hit, and a little longer to settle.
    private const int FlightFrames = 45;

    // The debug inputs the capture tool presses to keep the grapple on the piece between shots.
    private const string HoldTool = "dev_hold_use_tool";
    private const string ReleaseTool = "dev_release_use_tool";

    private static readonly PartId Console = new("console");
    private static readonly PartId Panel = new("panel-port-1a");

    // In the ship's frame: the panel hangs 1.5 m to starboard of the eye, with its face to the console, which is 1.6 m
    // further on. The eye looks along the line to the console.
    private static readonly Vector3 Eye = new(-3.9f, -1.4f, -9);
    private static readonly Vector3 PanelAt = new(-2.4f, -1.4f, -9);

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        BaySmoke.Sever(Bay, Bay.Ship.Graph.JointsOf(Panel));
        var panel = (RigidBody3D)Bay.Ship.Bodies.Of(Panel);
        panel.GlobalPosition += Bay.Ship.ToGlobal(PanelAt) - PieceBodies.CenterOf(panel);
        var tree = GetTree();
        await SmokeChecks.Tap(tree, ToolControls.SelectGrapple);
        await BaySmoke.LookFrom(Bay, Eye, PanelAt);
        await SmokeChecks.Tap(tree, HoldTool);
        await SmokeChecks.PhysicsFrames(tree, 2);
        SmokeChecks.ExpectEqual(Input.IsActionPressed(ToolControls.UseTool), true, "the use-tool key held down");
        SmokeChecks.ExpectEqual(Bay.Player.Tools.Hand.Grapple.Tether?.Part, Panel, "the part on the grapple");
        await SmokeChecks.Tap(tree, ToolControls.ThrowPiece);
        await SmokeChecks.PhysicsFrames(tree, FlightFrames);
        await SmokeChecks.Tap(tree, ReleaseTool);
        SmokeChecks.ExpectEqual(Input.IsActionPressed(ToolControls.UseTool), false, "use-tool after the release");

        // The hauler docks with the console at 90% (DevHauler.ConsoleCondition), so the knock took it below 80%. The
        // panel check proves the throw wore the panel, not that the panel arrived new.
        var console = (float)Bay.Ship.Graph.Part(Console).Condition;
        SmokeChecks.ExpectBelow(console, 0.8f, "the console's condition after the throw");
        SmokeChecks.ExpectBelow((float)Bay.Ship.Graph.Part(Panel).Condition, 1, "the thrown panel's condition");
        SmokeChecks.Pass(this);
    }
}
