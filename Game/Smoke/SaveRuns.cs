using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Core.Shuttle;
using WriteOff.Core.Sorting;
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
        await SmokeChecks.Tap(tree, UiActions.LaunchShuttle);
        await SmokeChecks.Tap(tree, UiActions.BoardShuttle);
        SmokeChecks.ExpectEqual(desk.Hangar.State, ShuttleState.Parked, "the shuttle once home and left");
    }

    /// <summary>Cuts five parts off the wreck and moves two of them into bins: a plate and a component.</summary>
    public static void CutAndBin(BreakingBay bay)
    {
        var cutter = new PartCutter(bay.Ship);
        var keel = bay.Ship.Graph.Keel;
        var plate = cutter.CutFree(part => part.Kind == PartKind.Plate && part.Id != keel)!;
        var part = cutter.CutFree(each => each.Kind == PartKind.Component && each.Id != keel)!;
        for (var more = 2; more < Pieces; more++)
        {
            cutter.CutFree(each => each.Id != keel);
        }

        var metal = plate.Composition.MaxBy(entry => entry.Mass)!.MaterialId;
        Bin(bay, plate, point => point.MaterialId == metal);
        Bin(bay, part, point => point.Kind == DropKind.PartsRack);
    }

    public static string Signs(BreakingBay bay) =>
        string.Join('\n', bay.Drops.Reports.Select(report => report.Text));

    /// <summary>How many parts and joints are not as the wreck was made.</summary>
    public static int Cuts(BreakingBay bay)
    {
        var changes = BaySaves.Of(bay).Changes;
        return changes.Parts.Count + changes.Joints.Count + changes.RemovedParts.Count + changes.RemovedJoints.Count;
    }

    private static void Bin(BreakingBay bay, Part part, System.Func<DropPoint, bool> fits)
    {
        var point = bay.Drops.Reports.Select(report => report.Point).First(fits);
        var body = (RigidBody3D)bay.Ship.Bodies.Of(part.Id);
        var at = PieceBodies.CenterIn(bay.Drops, body);
        body.GlobalPosition += bay.Drops.ToGlobal(point.Center.ToGodot()) - bay.Drops.ToGlobal(at);
        body.LinearVelocity = Vector3.Zero;
        body.AngularVelocity = Vector3.Zero;
    }
}
