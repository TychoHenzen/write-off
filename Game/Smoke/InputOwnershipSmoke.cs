using Godot;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Smoke;

/// <summary>Checks that held and queued input belongs to the controls overlay while drift continues.</summary>
public partial class InputOwnershipSmoke : Node
{
    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        await SmokeChecks.PhysicsFrames(tree, 2);
        Bay.Player.GlobalPosition = new Vector3(1000, 1000, 1000);
        Bay.Player.Velocity = new Vector3(1, 0, 0);
        Input.ActionPress("thrust_forward");
        await SmokeChecks.Tap(tree, UiActions.ToggleHelp);
        SmokeChecks.ExpectEqual(InputOwnership.GameplayEnabled, false, "whether the overlay owns input");
        SmokeChecks.ExpectEqual(Input.MouseMode, Input.MouseModeEnum.Visible, "whether the pointer is free");
        var velocityAtOpen = Bay.Player.Velocity;
        await SmokeChecks.PhysicsFrames(tree, 12);
        SmokeChecks.ExpectBelow((Bay.Player.Velocity - velocityAtOpen).Length(), 0.001f,
            "the velocity change from held thrust behind the overlay");
        SmokeChecks.ExpectAbove(Bay.Player.GlobalPosition.X, 1000, "whether drift continues behind the overlay");
        Input.ParseInputEvent(new InputEventAction { Action = "select_cutter", Pressed = true });
        await SmokeChecks.PhysicsFrames(tree, 1);
        SmokeChecks.ExpectEqual(Bay.Player.Tools.Hand.Selection.Tool.ToString(), "Driver",
            "whether hidden tool selection reaches the hand");
        Input.ParseInputEvent(new InputEventAction { Action = "select_cutter", Pressed = false });

        var facing = Bay.Player.Tools.Camera.GlobalBasis;
        Input.ParseInputEvent(new InputEventMouseMotion { ScreenRelative = new Vector2(30, 20) });
        await SmokeChecks.Tap(tree, UiActions.ReleaseMouse);
        SmokeChecks.ExpectEqual(Bay.Hud.Help.Visible, false, "whether Escape closes the controls sheet");
        SmokeChecks.ExpectEqual(InputOwnership.GameplayEnabled, true, "whether gameplay owns input after close");
        SmokeChecks.ExpectEqual(Input.MouseMode, MouseLook.Held, "whether the pointer returns to play");
        await SmokeChecks.PhysicsFrames(tree, 2);
        SmokeChecks.ExpectEqual(Bay.Player.Tools.Camera.GlobalBasis.IsEqualApprox(facing), true,
            "whether queued mouse travel turns the view after close");
        Input.ActionRelease("thrust_forward");
        await SmokeChecks.Tap(tree, "thrust_forward");
        SmokeChecks.ExpectAbove(Bay.Player.Velocity.Length(), 1, "whether fresh thrust resumes play");
        Input.ActionRelease("thrust_forward");
        SmokeChecks.Pass(this);
    }
}
