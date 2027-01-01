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
            KeyEvent(true);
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
            KeyEvent(false);
            await SmokeChecks.PhysicsFrames(tree, 2);
            KeyEvent(true);
            await SmokeChecks.PhysicsFrames(tree, 3);
            SmokeChecks.ExpectAbove((bay.Player.Velocity - heldVelocity).Length(), 0.001f, "fresh remapped thrust");
        }
        finally
        {
            KeyEvent(false);
            InputMap.ActionEraseEvent(Thrust, mapped);
        }
    }

    private static void KeyEvent(bool pressed) =>
        Input.ParseInputEvent(new InputEventKey { PhysicalKeycode = Key.K, Pressed = pressed });
}
