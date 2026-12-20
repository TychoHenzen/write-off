using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A step of <see cref="ReleasedEffectsSmoke"/>: when the jaws let go, a free piece of the ship that is not kept leaves
/// the bay with the ship, and a free piece that is kept stays in play.
/// </summary>
public static class ReleasedPieceChecks
{
    // Past the frame in which a discarded node is freed.
    private const int FreedFrames = 2;

    /// <summary>Docks a hauler, sets two pieces of it loose and lets the jaws go with one of them kept.</summary>
    public static async Task Expect(SceneTree tree, ShipView ship)
    {
        await SmokeChecks.Tap(tree, UiActions.NextHauler);
        var pieces = LoosenTwo(ship);
        var kept = pieces.Take(1).ToList();
        var gone = pieces.Skip(1).ToList();
        ship.Clear(kept);
        ExpectOut(ship, gone);
        await SmokeChecks.PhysicsFrames(tree, FreedFrames);
        SmokeChecks.ExpectEqual(gone.Any(Node.IsInstanceValid), false, "whether a piece not kept is freed");
        SmokeChecks.ExpectEqual(kept.All(Node.IsInstanceValid), true, "whether the piece kept is in play");
        SmokeChecks.ExpectEqual(kept.All(piece => piece.IsInsideTree()), true, "whether the piece kept is in the bay");
        SmokeChecks.ExpectEqual(ship.Bodies.Free.All.SequenceEqual(kept), true, "the free pieces after the release");
    }

    // Cuts the ship until two free pieces of it lie in the bay.
    private static List<RigidBody3D> LoosenTwo(ShipView ship)
    {
        for (var cuts = 0; cuts < ship.Graph.Joints.Count && ship.Bodies.Free.All.Count < 2; cuts++)
        {
            var graph = ship.Graph;
            var splits = graph.Joints.Select(joint => Severing.Sever(graph, joint.Id, 0));
            var cut = splits.FirstOrDefault(severed => severed.Split is not null);
            SmokeChecks.ExpectEqual(cut is not null, true, "whether a cut still sets a piece loose");
            ship.Apply(cut!);
        }

        var pieces = ship.Bodies.Free.All.ToList();
        SmokeChecks.ExpectAbove(pieces.Count, 1, "the free pieces of the ship before the release");
        return pieces;
    }

    private static void ExpectOut(ShipView ship, List<RigidBody3D> gone)
    {
        var inBay = gone.Any(piece => piece.IsInsideTree());
        SmokeChecks.ExpectEqual(inBay, false, "whether a piece not kept is in the bay as the jaws let go");
        var left = ship.GetChildren().OfType<RigidBody3D>().Intersect(gone).Count();
        SmokeChecks.ExpectEqual(left, 0, "the pieces not kept that are still children of the ship");
    }
}
