using Godot;

namespace WriteOff.Game.Common;

/// <summary>The mouse look of the suit and the shuttle: the mouse stays captured for looking until released.</summary>
public static class MouseLook
{
    /// <summary>
    /// The mouse mode for looking around: the pointer hidden and held in the game's window, so that its travel turns
    /// the view. A window that cannot take the keyboard focus has nobody playing in it, as when the capture tool
    /// renders frames while someone works at the machine, so there the mode leaves the pointer free.
    /// </summary>
    public static Input.MouseModeEnum Held =>
        ((SceneTree)Engine.GetMainLoop()).Root.Unfocusable || DisplayServer.GetName() == "headless"
            ? Input.MouseModeEnum.Visible
            : Input.MouseModeEnum.Captured;

    /// <summary>
    /// Frees the mouse on the release control and captures it again on a click, and gives the mouse travel of
    /// <paramref name="event"/> in pixels while the mouse is captured.
    /// </summary>
    public static Vector2 Travel(InputEvent @event)
    {
        if (IsReleased(@event))
        {
            Release();
            return Vector2.Zero;
        }

        CaptureOnClick(@event);
        return Motion(@event);
    }

    private static bool IsReleased(InputEvent @event) => @event.IsActionPressed(UiActions.ReleaseMouse);

    private static void Release() => Input.MouseMode = Input.MouseModeEnum.Visible;

    private static void CaptureOnClick(InputEvent @event)
    {
        if (@event is InputEventMouseButton { Pressed: true })
        {
            Input.MouseMode = Held;
        }
    }

    private static Vector2 Motion(InputEvent @event) =>
        Input.MouseMode == Input.MouseModeEnum.Captured || DisplayServer.GetName() == "headless"
            ? (@event as InputEventMouseMotion)?.ScreenRelative ?? Vector2.Zero
            : Vector2.Zero;
}
