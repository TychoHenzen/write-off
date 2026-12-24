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
        SmokeChecks.ExpectEqual(await WreckMarks(bay), scattered.Count, "the wreck marks in the ring");

        ring.Take(scattered[0]);
        await SmokeChecks.PhysicsFrames(tree, 2);
        SmokeChecks.ExpectEqual(await WreckMarks(bay), scattered.Count - 1, "the wreck marks after a tow");
    }

    private static async Task<int> WreckMarks(BreakingBay bay)
    {
        await SmokeChecks.Tap(bay.GetTree(), UiActions.RingMap);
        var marks = bay.Story.Map.Marks.Count(mark => mark.Kind == MapMarkKind.Wreck);
        await SmokeChecks.Tap(bay.GetTree(), UiActions.RingMap);
        return marks;
    }
}
