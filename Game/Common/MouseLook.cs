using Godot;

namespace WriteOff.Game.Common;

/// <summary>The mouse look of the suit and the shuttle: the mouse stays captured for looking until released.</summary>
public static class MouseLook
{
    /// <summary>
    /// Hides the mouse pointer and holds it in the game's window, so that its travel turns the view. A window that
    /// cannot take the keyboard focus has nobody playing in it, as when the capture tool renders frames while someone
    /// works at the machine, so there the pointer stays free.
    /// </summary>
    public static void Capture()
    {
        var window = ((SceneTree)Engine.GetMainLoop()).Root;
        Input.MouseMode = window.Unfocusable ? Input.MouseModeEnum.Visible : Input.MouseModeEnum.Captured;
    }

    /// <summary>
    /// Frees the mouse on the release control and captures it again on a click, and gives the mouse travel of
    /// <paramref name="event"/> in pixels while the mouse is captured.
    /// </summary>
    public static Vector2 Travel(InputEvent @event)
    {
        if (@event.IsActionPressed(UiActions.ReleaseMouse))
        {
            Input.MouseMode = Input.MouseModeEnum.Visible;
            return Vector2.Zero;
        }

        if (@event is InputEventMouseButton { Pressed: true })
        {
            Capture();
        }

        return Input.MouseMode == Input.MouseModeEnum.Captured && @event is InputEventMouseMotion motion
            ? motion.ScreenRelative
            : Vector2.Zero;
    }
}
