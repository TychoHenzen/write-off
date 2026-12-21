using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Core.Shuttle;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Saves;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Smoke;

/// <summary>What the check of saving does to the bay, and what it reads of it.</summary>
public static class SaveRuns
{
    private const int Pieces = 5;

    /// <summary>Flies out to the ring and home, with a save refused while the player is aboard.</summary>
    public static async Task FlyOutAndBack(BreakingBay bay, SaveDesk desk)
    {
        var tree = bay.GetTree();
        await SmokeChecks.Tap(tree, UiActions.BoardShuttle);
        await SmokeChecks.Tap(tree, UiActions.LaunchShuttle);
        await SmokeChecks.Tap(tree, UiActions.SaveGame);
        var notice = desk.Hangar.Cockpit.Notice.Text;
        SmokeChecks.ExpectEqual(notice, "Leave the shuttle to save the game", "the notice of a save aboard");
        SmokeChecks.ExpectEqual(new SaveFolder(desk.Folder).List().Count, 0, "the saves taken aboard");
        // A hit crushes parts of a wreck out in the ring, which the save must keep.
        DockCrushChecks.Hit(desk.Ring.Bodies[0]);
        await SmokeChecks.Tap(tree, UiActions.LaunchShuttle);
        await SmokeChecks.Tap(tree, UiActions.BoardShuttle);
        SmokeChecks.ExpectEqual(desk.Hangar.State, ShuttleState.Parked, "the shuttle once home and left");
    }

    /// <summary>Cuts five parts off the wreck, moves two plates of one metal into its bin and drains a part.</summary>
    public static void CutAndBin(BreakingBay bay)
    {
        var cutter = new PartCutter(bay.Ship);
        var keel = bay.Ship.Graph.Keel;
        var first = cutter.CutFree(part => part.Kind == PartKind.Plate && part.Id != keel)!;
        var metal = Metal(first);
        var second = cutter.CutFree(part => part.Kind == PartKind.Plate && part.Id != keel && Metal(part) == metal)!;
        for (var more = 2; more < Pieces; more++)
        {
            cutter.CutFree(each => each.Id != keel);
        }

        var bin = bay.Drops.Reports.Select(report => report.Point).First(point => point.MaterialId == metal);
        Move(bay, first, bin.Center);
        Move(bay, second, bin.Center + System.Numerics.Vector3.UnitY);
        var wet = bay.Ship.Graph.Parts.First(part => part.Fluids.Count > 0);
        var drained = Draining.Drain(bay.Ship.Graph, wet.Id);
        bay.Ship.Apply(drained);
        bay.Drops.Tanks.Pump(drained.Fluids);
    }

    public static string Signs(BreakingBay bay) =>
        string.Join('\n', bay.Drops.Reports.Select(report => report.Text));

    /// <summary>How many parts and joints are not as the wreck was made.</summary>
    public static int Cuts(BreakingBay bay)
    {
        var changes = BaySaves.Of(bay).Changes;
        return changes.Parts.Count + changes.Joints.Count + changes.RemovedParts.Count + changes.RemovedJoints.Count;
    }

    private static string Metal(Part part) => part.Composition.MaxBy(entry => entry.Mass)!.MaterialId;

    private static void Move(BreakingBay bay, Part part, System.Numerics.Vector3 to)
    {
        var body = (RigidBody3D)bay.Ship.Bodies.Of(part.Id);
        var at = PieceBodies.CenterIn(bay.Drops, body);
        body.GlobalPosition += bay.Drops.ToGlobal(to.ToGodot()) - bay.Drops.ToGlobal(at);
        body.LinearVelocity = Vector3.Zero;
        body.AngularVelocity = Vector3.Zero;
    }
}
