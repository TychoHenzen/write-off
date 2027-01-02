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
        var craft = bay.GetNode<ShuttleCraft>("Shuttle");
        var ring = bay.GetNode<RingField>("Ring");
        await SmokeChecks.Tap(tree, UiActions.BoardShuttle);
        await SmokeChecks.Tap(tree, UiActions.LaunchShuttle);
        await ring.BuildAsync();
        var layout = DataFiles.Load<RingLayout>("ring.json");
        var beaconSpot = layout.OnBand(bay.Story.World.Story.AnchorOf("beacon").Spot).Position;
        var beacon = beaconSpot.ToGodot();
        var at = ring.GlobalPosition + beacon;
        craft.Place(at + new Vector3(40, 0, 0), at, ShuttleState.Flying);
        await SmokeChecks.PhysicsFrames(tree, 5);
        var status = bay.GetNode<ShuttleHud>("ShuttleHud").Status.Text;
        SmokeChecks.ExpectEqual(status.EndsWith("near Old salvage beacon"), true, "the status line by the beacon");

        await SmokeChecks.Tap(tree, UiActions.RingMap);
        craft.Place(at + new Vector3(40, 0, 0), at + new Vector3(40, 0, -1), ShuttleState.Flying);
        await SmokeChecks.PhysicsFrames(tree, 2);
        var shuttle = bay.Story.Map.Marks.Single(mark => mark.Kind == MapMarkKind.Shuttle);
        SmokeChecks.ExpectBelow(Mathf.Abs(shuttle.HeadingRadians), 0.1f, "the live shuttle heading on the map");
        var place = bay.Story.Map.Marks.Single(mark => mark.Kind == MapMarkKind.Place);
        SmokeChecks.ExpectBelow((shuttle.At - place.At).Length(), 50, "how far the shuttle lies from the beacon");
        var targetAt = bay.Story.Map.ScreenPoint(place);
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
        await SmokeChecks.PhysicsFrames(tree, 2);
        SmokeChecks.ExpectEqual(bay.Story.Map.Selected?.Id, place.Id, "known clue selection");
        SmokeChecks.ExpectEqual(bay.GetNode<ShuttleHud>("ShuttleHud").Waypoint.StartsWith(place.Label),
            true, "the waypoint reaches the cockpit");
        await SmokeChecks.Tap(tree, UiActions.RingMap);
        await ShuttleOverlayInputCheck.Compare(bay, tree);
        await RingMapAdriftCheck.ExpectTakenWreckLeaves(bay);
        await SmokeChecks.Tap(tree, UiActions.LaunchShuttle);
        await SmokeChecks.Tap(tree, UiActions.BoardShuttle);
    }
}
