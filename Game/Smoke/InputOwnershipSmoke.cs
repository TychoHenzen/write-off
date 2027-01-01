using Godot;
using WriteOff.Core.Tools;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Smoke;

/// <summary>Checks that held and queued input belongs to the controls overlay while drift continues.</summary>
public partial class InputOwnershipSmoke : Node
{
    private static readonly Vector3 Eye = new(0.6f, -2.3f, -10.8f);
    private static readonly Vector3 Bolt = new(0.6f, -2.9f, -9);

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        await SmokeChecks.PhysicsFrames(tree, 2);
        await BaySmoke.LookFrom(Bay, Eye, Bolt);
        BaySmoke.ExpectTarget(Bay, Bolt);
        Bay.Player.Velocity = new Vector3(1, 0, 0);
        Input.ActionPress(ToolControls.UseTool);
        await SmokeChecks.PhysicsFrames(tree, 2);
        var progressAtOpen = Bay.Player.Tools.Hand.Progress?.Fraction ?? 0;
        SmokeChecks.ExpectAbove(progressAtOpen, 0, "whether the held driver has started cutting");
        Input.ActionPress("thrust_forward");
        await SmokeChecks.Tap(tree, UiActions.ToggleHelp);
        SmokeChecks.ExpectEqual(InputOwnership.GameplayEnabled, false, "whether the overlay owns input");
        SmokeChecks.ExpectEqual(Input.MouseMode, Input.MouseModeEnum.Visible, "whether the pointer is free");
        await HeldInputBlocked(tree, progressAtOpen);
        await EscapeAndResume(tree);
        await DrainOverlayInputCheck.Check(Bay, tree);
        await RemappedRearmCheck.Check(Bay, tree);
        SmokeChecks.Pass(this);
    }

    private async System.Threading.Tasks.Task HeldInputBlocked(SceneTree tree, float progressAtOpen)
    {
        var velocityAtOpen = Bay.Player.Velocity;
        var positionAtOpen = Bay.Player.GlobalPosition;
        await SmokeChecks.PhysicsFrames(tree, 12);
        SmokeChecks.ExpectBelow((Bay.Player.Velocity - velocityAtOpen).Length(), 0.001f,
            "the velocity change from held thrust behind the overlay");
        SmokeChecks.ExpectAbove(Bay.Player.GlobalPosition.X, positionAtOpen.X,
            "whether drift continues behind the overlay");
        SmokeChecks.ExpectEqual((Bay.Player.Tools.Hand.Progress?.Fraction ?? 0) > progressAtOpen, false,
            "whether hidden held cutting advances behind the overlay");
        Input.ParseInputEvent(new InputEventAction { Action = "select_cutter", Pressed = true });
        await SmokeChecks.PhysicsFrames(tree, 1);
        SmokeChecks.ExpectEqual(Bay.Player.Tools.Hand.Selection.Tool.ToString(), "Driver",
            "whether hidden tool selection reaches the hand");
        Input.ParseInputEvent(new InputEventAction { Action = "select_cutter", Pressed = false });

    }

    private async System.Threading.Tasks.Task EscapeAndResume(SceneTree tree)
    {
        var facing = Bay.Player.Tools.Camera.GlobalBasis;
        var velocity = Bay.Player.Velocity;
        Input.ParseInputEvent(new InputEventMouseMotion { ScreenRelative = new Vector2(30, 20) });
        await SmokeChecks.Tap(tree, UiActions.ReleaseMouse);
        SmokeChecks.ExpectEqual(Bay.Hud.Help.Visible, false, "whether Escape closes the controls sheet");
        SmokeChecks.ExpectEqual(InputOwnership.GameplayEnabled, true, "whether gameplay owns input after close");
        SmokeChecks.ExpectEqual(Input.MouseMode, MouseLook.Held, "whether the pointer returns to play");
        ConfirmFocusedPointer();
        await SmokeChecks.PhysicsFrames(tree, 2);
        SmokeChecks.ExpectEqual(Bay.Player.Tools.Camera.GlobalBasis.IsEqualApprox(facing), true,
            "whether queued mouse travel turns the view after close");
        SmokeChecks.ExpectBelow((Bay.Player.Velocity - velocity).Length(), 0.001f, "stale held thrust after Escape");
        SmokeChecks.ExpectEqual(Bay.Player.Tools.Hand.Progress?.Fraction ?? 0, 0f, "stale held driver after Escape");
        Input.ActionRelease(ToolControls.UseTool);
        await BaySmoke.LookFrom(Bay, Eye, Bolt);
        await SmokeChecks.Hold(tree, ToolControls.UseTool, 2);
        SmokeChecks.ExpectAbove(Bay.Player.Tools.Hand.Progress?.Fraction ?? 0, 0,
            "whether deliberate cutting resumes after the overlay closes");
        Input.ActionRelease("thrust_forward");
        await SmokeChecks.Tap(tree, "thrust_forward");
        SmokeChecks.ExpectAbove(Bay.Player.Velocity.Length(), 1, "whether fresh thrust resumes play");
        Input.ActionRelease("thrust_forward");
    }
    private void ConfirmFocusedPointer()
    {
        if (DisplayServer.GetName() != "headless")
        {
            SmokeChecks.ExpectEqual(GetWindow().HasFocus(), true, "whether the actual game window has focus");
            SmokeChecks.ExpectEqual(Input.MouseMode, Input.MouseModeEnum.Captured, "the focused pointer mode");
            GD.Print($"FOCUSED INPUT: {DisplayServer.GetName()}, {GetWindow().Size}, {Input.MouseMode}");
        }
    }
}
