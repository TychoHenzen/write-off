using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Ring;
using WriteOff.Core.Shuttle;
using WriteOff.Core.Story;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Ring;
using WriteOff.Game.Shuttle;

namespace WriteOff.Game.Smoke;

internal static class RingMapFlightCheck
{
    internal static async Task FlyByBeacon(BreakingBay bay, SceneTree tree)
    {
        await SetAtBeacon(bay, tree);
        await SelectBeacon(bay, tree);
        await SmokeChecks.Tap(tree, UiActions.RingMap);
        await ShuttleOverlayInputCheck.Compare(bay, tree);
        await RingMapAdriftCheck.ExpectTakenWreckLeaves(bay);
        await SmokeChecks.Tap(tree, UiActions.LaunchShuttle);
        await SmokeChecks.Tap(tree, UiActions.BoardShuttle);
    }

    private static async Task SetAtBeacon(BreakingBay bay, SceneTree tree)
    {
        var craft = bay.GetNode<ShuttleCraft>("Shuttle");
        var ring = bay.GetNode<RingField>("Ring");
        await SmokeChecks.Tap(tree, UiActions.BoardShuttle);
        await SmokeChecks.Tap(tree, UiActions.LaunchShuttle);
        await ring.BuildAsync();
        var spot = DataFiles.Load<RingLayout>("ring.json")
            .Debris.OnBand(bay.Story.World.Story.AnchorOf("beacon").Spot).Position;
        var beacon = ring.GlobalPosition + spot.ToGodot();
        craft.Place(beacon + new Vector3(40, 0, 0), beacon, ShuttleState.Flying);
        await SmokeChecks.PhysicsFrames(tree, 5);
        var status = bay.GetNode<ShuttleHud>("ShuttleHud").Status.Text;
        SmokeChecks.ExpectEqual(status.EndsWith("near Old salvage beacon"), true, "the status line by the beacon");
    }

    private static async Task SelectBeacon(BreakingBay bay, SceneTree tree)
    {
        var craft = bay.GetNode<ShuttleCraft>("Shuttle");
        var ring = bay.GetNode<RingField>("Ring");
        var beacon = ring.GlobalPosition + DataFiles.Load<RingLayout>("ring.json")
            .Debris.OnBand(bay.Story.World.Story.AnchorOf("beacon").Spot).Position.ToGodot();
        await SmokeChecks.Tap(tree, UiActions.RingMap);
        craft.Place(beacon + new Vector3(40, 0, 0), beacon + new Vector3(40, 0, -1), ShuttleState.Flying);
        await SmokeChecks.PhysicsFrames(tree, 2);
        var shuttle = bay.Story.Map.Marks.Single(mark => mark.Kind == MapMarkKind.Shuttle);
        var place = bay.Story.Map.Marks.Single(mark => mark.Kind == MapMarkKind.Place);
        SmokeChecks.ExpectBelow(Mathf.Abs(shuttle.HeadingRadians), 0.1f, "the live shuttle heading on the map");
        SmokeChecks.ExpectBelow((shuttle.At - place.At).Length(), 50, "how far the shuttle lies from the beacon");
        var at = bay.Story.Map.ScreenPoint(place);
        tree.Root.PushInput(
            new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = true, Position = at },
            true);
        tree.Root.PushInput(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Position = at }, true);
        await SmokeChecks.PhysicsFrames(tree, 2);
        SmokeChecks.ExpectEqual(bay.Story.Map.Selected?.Id, place.Id, "known clue selection");
        SmokeChecks.ExpectEqual(bay.GetNode<ShuttleHud>("ShuttleHud").Waypoint.StartsWith(place.Label),
            true, "the waypoint reaches the cockpit");
    }
}
