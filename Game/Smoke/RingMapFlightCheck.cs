using System.Linq;
using System.Threading.Tasks;
using Godot;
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
        var beacon = bay.Story.World.Story.AnchorOf("beacon").Spot.Position.ToGodot();
        var at = ring.GlobalPosition + beacon;
        craft.Place(at + new Vector3(40, 0, 0), at, ShuttleState.Flying);
        await SmokeChecks.PhysicsFrames(tree, 5);
        var status = bay.GetNode<ShuttleHud>("ShuttleHud").Status.Text;
        SmokeChecks.ExpectEqual(status.EndsWith("near Old salvage beacon"), true, "the status line by the beacon");

        await SmokeChecks.Tap(tree, UiActions.RingMap);
        var shuttle = bay.Story.Map.Marks.Single(mark => mark.Kind == MapMarkKind.Shuttle);
        var place = bay.Story.Map.Marks.Single(mark => mark.Kind == MapMarkKind.Place);
        SmokeChecks.ExpectBelow((shuttle.At - place.At).Length(), 50, "how far the shuttle lies from the beacon");
        await SmokeChecks.Tap(tree, UiActions.RingMap);
        await ShuttleOverlayInputCheck.Compare(bay, tree);
        await RingMapAdriftCheck.ExpectTakenWreckLeaves(bay);
        await SmokeChecks.Tap(tree, UiActions.LaunchShuttle);
        await SmokeChecks.Tap(tree, UiActions.BoardShuttle);
    }
}
