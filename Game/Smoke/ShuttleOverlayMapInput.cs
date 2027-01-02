using Godot;
using WriteOff.Game.Common;

namespace WriteOff.Game.Smoke;

internal static class ShuttleOverlayMapInput
{
    public static void Send(SceneTree tree)
    {
        var center = tree.Root.GetVisibleRect().Size / 2;
        Wheel(tree, center);
        Drag(tree, center, center + new Vector2(24, 12));
        Motion(tree, center + new Vector2(24, 12), new Vector2(56, 33));
        SmokeChecks.ExpectEqual(InputOwnership.GameplayEnabled, false, "map keeps gameplay input");
    }

    public static void QueueLook(SceneTree tree) =>
        Input.ParseInputEvent(new InputEventMouseMotion
        {
            Position = tree.Root.GetVisibleRect().Size / 2 + new Vector2(30, 20),
            Relative = new Vector2(30, 20),
            ScreenRelative = new Vector2(30, 20)
        });

    private static void Wheel(SceneTree tree, Vector2 at) =>
        Button(tree, new InputEventMouseButton { ButtonIndex = MouseButton.WheelUp, Pressed = true, Position = at });

    private static void Drag(SceneTree tree, Vector2 start, Vector2 end)
    {
        Button(tree, new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = true, Position = start });
        Motion(tree, end, end - start);
        Button(tree, new InputEventMouseButton { ButtonIndex = MouseButton.Left, Position = end });
    }

    private static void Motion(SceneTree tree, Vector2 at, Vector2 relative) =>
        tree.Root.PushInput(new InputEventMouseMotion
        {
            Position = at,
            Relative = relative,
            ScreenRelative = relative
        }, true);

    private static void Button(SceneTree tree, InputEventMouseButton button) => tree.Root.PushInput(button, true);
}
