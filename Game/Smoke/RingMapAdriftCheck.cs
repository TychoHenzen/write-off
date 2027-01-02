using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Story;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Ring;

namespace WriteOff.Game.Smoke;

/// <summary>
/// Checks that the ring map marks the wrecks still adrift in the built ring: once the jaws take one home, the map no
/// longer marks it. Anchor wrecks never show as a wreck, since a fragment has to name them first.
/// </summary>
public static class RingMapAdriftCheck
{
    /// <summary>Takes a scattered wreck out of the ring and expects the map to lose its mark.</summary>
    public static async Task ExpectTakenWreckLeaves(BreakingBay bay)
    {
        var tree = bay.GetTree();
        var ring = bay.GetNode<RingField>("Ring");
        var scattered = ring.Bodies.Where(body => !bay.Story.World.IsAnchor(body.Seed)).ToList();
        await SmokeChecks.Tap(tree, UiActions.RingMap);
        SmokeChecks.ExpectEqual(WreckMarks(bay), scattered.Count, "the wreck marks in the ring");
        var target = scattered[0];
        var targetMark = bay.Story.Map.Marks.Single(mark => mark.Id == $"wreck:{target.Seed}");
        ExpectCoordinateParity(bay, ring, target);
        await SmokeChecks.PhysicsFrames(tree, 2);
        Select(bay, tree, targetMark);
        SmokeChecks.ExpectEqual(bay.Story.Map.Selected?.Id, targetMark.Id, "selecting a live wreck");

        ring.Take(target);
        await SmokeChecks.PhysicsFrames(tree, 2);
        SmokeChecks.ExpectEqual(bay.Story.Map.Visible, true, "the map stays open while a wreck leaves");
        SmokeChecks.ExpectEqual(WreckMarks(bay), scattered.Count - 1, "live wreck marks after a tow");
        SmokeChecks.ExpectEqual(bay.Story.Map.Selected, null, "removed wreck selection clears");
        SmokeChecks.ExpectEqual(bay.Story.ShuttleWaypoint, null, "removed wreck waypoint clears");
        await SmokeChecks.Tap(tree, UiActions.RingMap);
    }

    private static void ExpectCoordinateParity(BreakingBay bay, RingField ring, WreckBody target)
    {
        var station = bay.Story.Map.Marks.Single(mark => mark.Kind == MapMarkKind.Station);
        var targetMark = bay.Story.Map.Marks.Single(mark => mark.Id == $"wreck:{target.Seed}");
        var stationAt = new System.Numerics.Vector2(-ring.GlobalPosition.X, -ring.GlobalPosition.Z);
        var wreckAt = new System.Numerics.Vector2(
            target.Middle.X - ring.GlobalPosition.X,
            target.Middle.Z - ring.GlobalPosition.Z);
        SmokeChecks.ExpectBelow((station.At - stationAt).Length(), 0.01f, "station map coordinate parity");
        SmokeChecks.ExpectBelow((targetMark.At - wreckAt).Length(), 0.01f, "wreck map coordinate parity");
    }

    private static void Select(BreakingBay bay, SceneTree tree, MapMark target)
    {
        var at = bay.Story.Map.ScreenPoint(target);
        tree.Root.PushInput(Press(at), true);
        tree.Root.PushInput(Release(at), true);
    }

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

    private static int WreckMarks(BreakingBay bay) =>
        bay.Story.Map.Marks.Count(mark => mark.Kind == MapMarkKind.Wreck);
}
