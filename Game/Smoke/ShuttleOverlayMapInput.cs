using Godot;
using WriteOff.Game.Common;

namespace WriteOff.Game.Smoke;

internal static class ShuttleOverlayMapInput
{
    public static void Send(SceneTree tree)
    {
        var center = tree.Root.GetVisibleRect().Size / 2;
        tree.Root.PushInput(new InputEventMouseButton
        {
            ButtonIndex = MouseButton.WheelUp,
            Pressed = true,
            Position = center
        }, true);
        tree.Root.PushInput(new InputEventMouseButton
        {
            ButtonIndex = MouseButton.Left,
            Pressed = true,
            Position = center
        }, true);
        tree.Root.PushInput(new InputEventMouseMotion
        {
            Position = center + new Vector2(24, 12),
            Relative = new Vector2(24, 12),
            ScreenRelative = new Vector2(24, 12)
        }, true);
        tree.Root.PushInput(new InputEventMouseButton
        {
            ButtonIndex = MouseButton.Left,
            Pressed = false,
            Position = center + new Vector2(24, 12)
        }, true);
        tree.Root.PushInput(new InputEventMouseMotion
        {
            Position = center + new Vector2(80, 45),
            Relative = new Vector2(56, 33),
            ScreenRelative = new Vector2(56, 33)
        }, true);
        SmokeChecks.ExpectEqual(InputOwnership.GameplayEnabled, false, "map keeps gameplay input");
    }

    public static void QueueLook(SceneTree tree) =>
        Input.ParseInputEvent(new InputEventMouseMotion
        {
            Position = tree.Root.GetVisibleRect().Size / 2 + new Vector2(30, 20),
            Relative = new Vector2(30, 20),
            ScreenRelative = new Vector2(30, 20)
        });
}
