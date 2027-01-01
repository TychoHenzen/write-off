using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: the player holds the driver on each of the two bolts that hold the console to deck 1. The console
/// floats free on a rigid body of its own, intact and at rest, and the jaws still hold the keel.
/// </summary>
public partial class ToolSmoke : Node
{
    // 1.5 s with the driver on a bolt, at 60 physics frames a second, with a few frames to spare.
    private const int DriverFrames = 95;
    private const int SettleFrames = 30;
    private const float AtRest = 0.01f;

    // In the ship's frame: an eye behind the console, and the console's two bolts to the deck.
    private static readonly Vector3 Eye = new(0.6f, -2.3f, -10.8f);
    private static readonly Vector3 RightBolt = new(0.6f, -2.9f, -9);
    private static readonly Vector3 LeftBolt = new(-0.6f, -2.9f, -9);

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        await Unbolt(RightBolt);
        var held = Bay.Ship.Bodies.Of(new PartId("console")) is StaticBody3D;
        SmokeChecks.ExpectEqual(held, true, "whether one bolt still holds the console");
        await Unbolt(LeftBolt);

        var console = Bay.Ship.Bodies.Of(new PartId("console"));
        SmokeChecks.ExpectEqual(console is RigidBody3D, true, "the console has a rigid body once its last bolt is out");
        SmokeChecks.ExpectEqual(Bay.Ship.Graph.Part(new PartId("console")).Slag, 0, "the slag the driver left");
        var keel = Bay.Ship.Bodies.Of(Bay.Ship.Graph.Keel);
        SmokeChecks.ExpectEqual(keel is StaticBody3D, true, "the keel is still on the clamped body");
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        var rigid = (RigidBody3D)console;
        SmokeChecks.ExpectBelow(rigid.LinearVelocity.Length(), AtRest, "the freed console's speed");
        SmokeChecks.ExpectBelow(rigid.AngularVelocity.Length(), AtRest, "the freed console's spin");
        SmokeChecks.Pass(this);
    }

    private async Task Unbolt(Vector3 bolt)
    {
        await BaySmoke.LookFrom(Bay, Eye, bolt);
        BaySmoke.ExpectTarget(Bay, bolt);
        SmokeChecks.ExpectEqual(Bay.Hud.Tool.Visible, true, "the context cue when the driver aims at a joint");
        var slot = Bay.Hud.Readouts.ToolChoices.GetChild<Label>(0);
        SmokeChecks.ExpectEqual(slot.GetThemeStylebox("normal"), Bay.Hud.Readouts.SelectedToolStyle,
            "the selected driver slot");
        SmokeChecks.ExpectEqual(Bay.Hud.Tool.Text.Split('\n').Length <= 4, true,
            "whether the visible tool cue stays compact");
        SmokeChecks.ExpectEqual(Bay.Hud.Tool.Text.Contains("ferrous"), true,
            "whether the compact tool cue shows the target material");
        SmokeChecks.ExpectEqual(Bay.Hud.Readouts.ToolSlot.TooltipText.Contains("Part value"), true,
            "whether the full part value remains available from the tool panel");
        await SmokeChecks.Hold(GetTree(), ToolControls.UseTool, DriverFrames);
        SmokeChecks.ExpectEqual(BaySmoke.JointAt(Bay, bolt), null, $"the joint at {bolt} after the driver");
    }
}
