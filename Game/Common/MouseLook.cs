using Godot;

namespace WriteOff.Game.Common;

/// <summary>The mouse pointer, as the game holds it while the player looks around.</summary>
public static class MouseLook
{
    /// <summary>
    /// Hides the pointer and holds it in the window of <paramref name="node"/>, so that its travel turns the view. A
    /// window that cannot take the keyboard focus has nobody playing in it, as when the capture tool renders frames
    /// while someone works at the machine, so there the pointer stays free.
    /// </summary>
    public static void Capture(Node node) =>
        Input.MouseMode = node.GetWindow().Unfocusable ? Input.MouseModeEnum.Visible : Input.MouseModeEnum.Captured;
}
