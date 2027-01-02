using System.Threading.Tasks;
using Godot;
using WriteOff.Game.Common;
using WriteOff.Game.Shuttle;

namespace WriteOff.Game.Smoke;

internal static class ShuttleOverlayRearm
{
    public static async Task CloseAndRearm(SceneTree tree, ShuttleCraft craft)
    {
        var velocity = craft.Velocity;
        var facingAtClose = craft.Quaternion;
        await SmokeChecks.Tap(tree, UiActions.ReleaseMouse);
        await SmokeChecks.PhysicsFrames(tree, 4);
        SmokeChecks.ExpectBelow((craft.Velocity - velocity).Length(), 0.001f, "stale held shuttle thrust after Escape");
        SmokeChecks.ExpectEqual(craft.Quaternion.IsEqualApprox(facingAtClose), true, "queued look after Escape");
        Input.ActionRelease("thrust_forward");
        Input.ActionRelease("roll_left");
        Input.ActionRelease(UiActions.FieldStrip);
        await SmokeChecks.PhysicsFrames(tree, 2);
        await SmokeChecks.Hold(tree, "thrust_forward", 3);
        SmokeChecks.ExpectAbove((craft.Velocity - velocity).Length(), 0.001f, "fresh deliberate shuttle thrust");
        var facing = craft.Quaternion;
        Input.MouseMode = Input.MouseModeEnum.Captured;
        craft._UnhandledInput(new InputEventMouseMotion { ScreenRelative = new Vector2(30, 20) });
        await SmokeChecks.PhysicsFrames(tree, 2);
        SmokeChecks.ExpectEqual(craft.Quaternion.IsEqualApprox(facing), false, "fresh deliberate shuttle look");
        Input.MouseMode = MouseLook.Held;
    }
}
