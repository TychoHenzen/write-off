using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Shuttle;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Shuttle;

namespace WriteOff.Game.Smoke;

/// <summary>What the checks of a week share: scouting a hauler in the ring and towing it home into the jaws.</summary>
public static class DayRun
{
    // The jaws reach out for 1.5 s and pull for 4 s, so a wreck is in the berth well within this many frames.
    private const int DrawFrames = 450;

    /// <summary>
    /// Flies out, scans a hauler the beam can take, sets the shuttle down with it in the capture zone as the flight
    /// home does, releases it into the empty jaws and flies home, then waits until the jaws have drawn it in.
    /// </summary>
    public static async Task BringHome(BreakingBay bay, ShuttleHangar hangar)
    {
        var tree = bay.GetTree();
        await SmokeChecks.Tap(tree, UiActions.BoardShuttle);
        await SmokeChecks.Tap(tree, UiActions.LaunchShuttle);
        await hangar.Ring.BuildAsync();
        var wreck = hangar.Ring.Bodies.First(body => body.Strip is null);
        hangar.Craft.Place(wreck.Middle + new Vector3(0, 20, 170), wreck.Middle, ShuttleState.Flying);
        await SmokeChecks.Tap(tree, UiActions.LongRangeScan);
        var scan = hangar.Cockpit.LongRange.Text;
        SmokeChecks.ExpectEqual(scan.Contains("mass", StringComparison.Ordinal), true, $"the scan's mass in {scan}");
        if (bay.Berth.Holding)
        {
            await SmokeChecks.Tap(tree, UiActions.ClearBerth);
        }

        DockStage.SetDown(bay, hangar, wreck);
        await SmokeChecks.Tap(tree, UiActions.TowLock);
        var seed = wreck.Seed;
        await SmokeChecks.Tap(tree, UiActions.TowRelease);
        SmokeChecks.ExpectEqual(hangar.Cockpit.Notice.Text, "The jaws hold the wreck", "the notice once released");
        await SmokeChecks.Tap(tree, UiActions.LaunchShuttle);
        await SmokeChecks.Tap(tree, UiActions.BoardShuttle);
        await Drawn(bay);
        SmokeChecks.ExpectEqual(bay.Berth.Fitting.Docked?.Named.Seed, seed, "the seed of the hauler in the jaws");
    }

    private static async Task Drawn(BreakingBay bay)
    {
        for (var frame = 0; frame < DrawFrames && bay.GetChildren().OfType<WreckDraw>().Any(); frame++)
        {
            await SmokeChecks.PhysicsFrames(bay.GetTree(), 1);
        }
    }
}
