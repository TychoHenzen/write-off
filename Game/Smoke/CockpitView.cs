using System.Linq;
using Godot;

namespace WriteOff.Game.Smoke;

/// <summary>
/// Where things are on the screen of a camera, for the checks that a player can see something. A headless window is
/// 64 x 64 pixels, so a check sets the window's size first, as <see cref="SmokeGui.SizeWindow(SceneTree)"/> does.
/// </summary>
public static class CockpitView
{
    /// <summary>The pixels <paramref name="metres"/> across the view span at <paramref name="point"/>.</summary>
    public static float Pixels(Camera3D camera, Vector3 point, float metres)
    {
        var half = camera.GlobalBasis.X * (metres / 2);
        return camera.UnprojectPosition(point + half).DistanceTo(camera.UnprojectPosition(point - half));
    }

    /// <summary>The screen rectangle that holds <paramref name="box"/>, a box in <paramref name="frame"/>.</summary>
    public static Rect2 ScreenRect(Camera3D camera, Transform3D frame, Aabb box)
    {
        var corners = Enumerable.Range(0, 8).Select(index => camera.UnprojectPosition(frame * box.GetEndpoint(index)));
        return corners.Aggregate(new Rect2(corners.First(), Vector2.Zero), (all, corner) => all.Expand(corner));
    }

    /// <summary>
    /// How many pixels of the real window one unit of the camera's screen coordinates is. The project's stretch setting
    /// draws a 1280 x 720 window in 1152 x 648 coordinates, so the unit is bigger than a pixel.
    /// </summary>
    public static float Scale(Camera3D camera) => (float)camera.GetWindow().Size.X / Window(camera).Size.X;

    /// <summary><paramref name="rect"/>, a rectangle in the camera's screen units, in real window pixels.</summary>
    public static Rect2 Real(Camera3D camera, Rect2 rect) =>
        new(rect.Position * Scale(camera), rect.Size * Scale(camera));

    /// <summary>Whether <paramref name="point"/> is in front of the camera and inside the window.</summary>
    public static bool Sees(Camera3D camera, Vector3 point) =>
        !camera.IsPositionBehind(point) && Window(camera).HasPoint(camera.UnprojectPosition(point));

    /// <summary>The rectangle of the window the camera draws into.</summary>
    public static Rect2 Window(Camera3D camera) => camera.GetViewport().GetVisibleRect();
}
