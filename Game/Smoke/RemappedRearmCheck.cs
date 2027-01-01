using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Tools;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Smoke;

/// <summary>Physical remapped gameplay binding is blocked until released; unrelated fresh input still works.</summary>
internal static class RemappedRearmCheck
{
    private const string Thrust = "thrust_forward";

    internal static async Task Check(BreakingBay bay, SceneTree tree)
    {
        bay.Player.GlobalPosition = new Vector3(0, 0, 35);
        bay.Player.LookAt(new Vector3(0, 0, 34));
        bay.Player.Velocity = Vector3.Zero;
        await SmokeChecks.PhysicsFrames(tree, 2);
        using var mapped = new InputEventKey { PhysicalKeycode = Key.K };
        InputMap.ActionAddEvent(Thrust, mapped);
        try
        {
            await Replay(bay, tree);
        }
        finally
        {
            KeyUp();
            InputMap.ActionEraseEvent(Thrust, mapped);
        }
    }

    private static async Task Replay(BreakingBay bay, SceneTree tree)
    {
        KeyDown();
        await SmokeChecks.PhysicsFrames(tree, 2);
        SmokeChecks.ExpectEqual(Input.IsActionPressed(Thrust), true, "the remapped key really holds thrust");
        await SmokeChecks.Tap(tree, UiActions.ToggleHelp);
        var heldVelocity = bay.Player.Velocity;
        await SmokeChecks.PhysicsFrames(tree, 4);
        await SmokeChecks.Tap(tree, UiActions.ReleaseMouse);
        await SmokeChecks.PhysicsFrames(tree, 4);
        SmokeChecks.ExpectBelow((bay.Player.Velocity - heldVelocity).Length(), 0.001f, "stale remapped thrust");
        await SmokeChecks.Tap(tree, ToolControls.SelectCutter);
        SmokeChecks.ExpectEqual(bay.Player.Tools.Hand.Selection.Tool, ToolKind.Cutter, "fresh unrelated selection");
        KeyUp();
        await SmokeChecks.PhysicsFrames(tree, 2);
        KeyDown();
        await SmokeChecks.PhysicsFrames(tree, 3);
        SmokeChecks.ExpectAbove((bay.Player.Velocity - heldVelocity).Length(), 0.001f, "fresh remapped thrust");
    }

    private static void KeyDown() =>
        Input.ParseInputEvent(new InputEventKey { PhysicalKeycode = Key.K, Pressed = true });

    private static void KeyUp() =>
        Input.ParseInputEvent(new InputEventKey { PhysicalKeycode = Key.K, Pressed = false });
}
