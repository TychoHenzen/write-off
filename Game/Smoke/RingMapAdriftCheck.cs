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
        var station = bay.Story.Map.Marks.Single(mark => mark.Kind == MapMarkKind.Station);
        SmokeChecks.ExpectBelow((station.At - new System.Numerics.Vector2(-ring.GlobalPosition.X, -ring.GlobalPosition.Z)).Length(),
            0.01f, "the station shares the map coordinate frame");
        SmokeChecks.ExpectBelow((targetMark.At - new System.Numerics.Vector2(
            target.Middle.X - ring.GlobalPosition.X, target.Middle.Z - ring.GlobalPosition.Z)).Length(),
            0.01f, "the live wreck shares the map coordinate frame");
        await SmokeChecks.PhysicsFrames(tree, 2);
        var targetAt = bay.Story.Map.ScreenPoint(targetMark);
        tree.Root.PushInput(new InputEventMouseButton
        {
            ButtonIndex = MouseButton.Left,
            Pressed = true,
            Position = targetAt
        }, true);
        tree.Root.PushInput(new InputEventMouseButton
        {
            ButtonIndex = MouseButton.Left,
            Pressed = false,
            Position = targetAt
        }, true);
        SmokeChecks.ExpectEqual(bay.Story.Map.Selected?.Id, targetMark.Id, "selecting a live wreck");

        ring.Take(target);
        await SmokeChecks.PhysicsFrames(tree, 2);
        SmokeChecks.ExpectEqual(bay.Story.Map.Visible, true, "the map stays open while a wreck leaves");
        SmokeChecks.ExpectEqual(WreckMarks(bay), scattered.Count - 1, "live wreck marks after a tow");
        SmokeChecks.ExpectEqual(bay.Story.Map.Selected, null, "removed wreck selection clears");
        SmokeChecks.ExpectEqual(bay.Story.ShuttleWaypoint, null, "removed wreck waypoint clears");
        await SmokeChecks.Tap(tree, UiActions.RingMap);
    }

    private static int WreckMarks(BreakingBay bay) =>
        bay.Story.Map.Marks.Count(mark => mark.Kind == MapMarkKind.Wreck);
}
