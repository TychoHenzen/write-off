using System.Threading.Tasks;
using Godot;

namespace WriteOff.Game.Smoke;

/// <summary>
/// What the scripted checks use to drive the GUI the way a player does: clicking a control with the mouse and typing
/// into the control with focus, both as input events.
/// </summary>
public static class SmokeGui
{
    /// <summary>
    /// Gives the window the project's size. Headless it is 64 x 64 pixels, so controls lay out too small to click.
    /// </summary>
    public static void SizeWindow(SceneTree tree) =>
        SizeWindow(
            tree,
            new Vector2I(
                ProjectSettings.GetSetting("display/window/size/viewport_width").AsInt32(),
                ProjectSettings.GetSetting("display/window/size/viewport_height").AsInt32()));

    /// <summary>Gives the window exactly <paramref name="size"/>, in pixels.</summary>
    public static void SizeWindow(SceneTree tree, Vector2I size) => tree.Root.Size = size;

    /// <summary>
    /// Clicks the middle of a control with the left mouse button: a press, then a release. It waits a frame first,
    /// so the click lands where the last frame laid the control out, as a player's would.
    /// </summary>
    public static async Task Click(SceneTree tree, Control control)
    {
        await SmokeChecks.PhysicsFrames(tree, 1);
        var viewportSize = control.GetViewport().GetVisibleRect().Size;
        var windowSize = tree.Root.Size;
        var scale = new Vector2(windowSize.X / viewportSize.X, windowSize.Y / viewportSize.Y);
        var at = control.GetGlobalRect().GetCenter() * scale;
        var press = LeftButton(at);
        press.Pressed = true;
        Input.ParseInputEvent(press);
        await SmokeChecks.PhysicsFrames(tree, 1);
        Input.ParseInputEvent(LeftButton(at));
        await SmokeChecks.PhysicsFrames(tree, 3);
    }

    /// <summary>Types text into the control with focus, one key press and release per character.</summary>
    public static async Task Type(SceneTree tree, string text)
    {
        foreach (var character in text)
        {
            var press = KeyFor(character);
            press.Pressed = true;
            Input.ParseInputEvent(press);
            Input.ParseInputEvent(KeyFor(character));
        }

        await SmokeChecks.PhysicsFrames(tree, 1);
    }

    private static InputEventMouseButton LeftButton(Vector2 at) =>
        new() { ButtonIndex = MouseButton.Left, Position = at, GlobalPosition = at };

    // A text box takes a printable character from the event's Unicode, but a line end only from the Enter key.
    private static InputEventKey KeyFor(char character) =>
        character == '\n' ? new InputEventKey { Keycode = Key.Enter } : new InputEventKey { Unicode = character };
}
