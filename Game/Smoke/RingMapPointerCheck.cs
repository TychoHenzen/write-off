using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Story;
using WriteOff.Game.Story;

namespace WriteOff.Game.Smoke;

internal static class RingMapPointerCheck
{
    public static async Task PanZoomAndSelect(RingMapScreen map, SceneTree tree)
    {
        await SmokeChecks.PhysicsFrames(tree, 2);
        var center = tree.Root.GetVisibleRect().Size / 2;
        var before = map.ViewFrame!.Value;
        ClickWheel(tree, center);
        await SmokeChecks.PhysicsFrames(tree, 1);
        var zoomed = map.ViewFrame!.Value;
        SmokeChecks.ExpectAbove(zoomed.Scale, before.Scale, "map wheel zoom");
        ClickAndDrag(tree, center, center + new Vector2(30, 20));
        await SmokeChecks.PhysicsFrames(tree, 1);
        SmokeChecks.ExpectEqual(map.ViewFrame!.Value.Offset,
            zoomed.Offset + new System.Numerics.Vector2(30, 20), "map drag pan");
        var target = map.Marks.First(mark => mark.Kind == MapMarkKind.Wreck);
        Click(tree, map.ScreenPoint(target));
        await SmokeChecks.PhysicsFrames(tree, 1);
        SmokeChecks.ExpectEqual(map.Selected?.Id, target.Id, "map selects a wreck by stable identity");
        Click(tree, Vector2.One * 8);
        await SmokeChecks.PhysicsFrames(tree, 1);
        SmokeChecks.ExpectEqual(map.Selected, null, "map clears selection on an empty click");
    }

    private static void ClickWheel(SceneTree tree, Vector2 at) => tree.Root.PushInput(new InputEventMouseButton
    {
        ButtonIndex = MouseButton.WheelUp,
        Pressed = true,
        Position = at
    }, true);

    private static void ClickAndDrag(SceneTree tree, Vector2 start, Vector2 end)
    {
        Send(tree, Press(start));
        tree.Root.PushInput(new InputEventMouseMotion { Position = end, Relative = end - start }, true);
        Send(tree, Release(end));
    }

    private static void Click(SceneTree tree, Vector2 at) => ClickAndDrag(tree, at, at);

    private static InputEventMouseButton Press(Vector2 at) => new()
    {
        ButtonIndex = MouseButton.Left,
        Pressed = true,
        Position = at
    };

    private static InputEventMouseButton Release(Vector2 at) => new()
    {
        ButtonIndex = MouseButton.Left,
        Position = at
    };

    private static void Send(SceneTree tree, InputEvent input) => tree.Root.PushInput(input, true);
}
