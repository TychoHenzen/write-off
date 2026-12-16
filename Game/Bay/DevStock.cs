using System;
using System.Linq;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Bay;

/// <summary>
/// What the debug input <c>dev_sort_stock</c> does: it cuts real parts of the wreck in the jaws free and sorts them
/// the way a player would, so the drop points' signs read real stock. A plate goes into the bin of its main
/// material, a dry part and a part drained first go onto the parts rack, and the drained fluid goes into the tank
/// farm. A part whose joints are live, because they hold fuel or air, stays where it is.
/// </summary>
public sealed class DevStock(BreakingBay bay)
{
    // How far above and below the rack's centre the two parts lie, so that neither lies on the other.
    private static readonly Vector3 Shelf = Vector3.Up * 1.5f;

    private readonly PartCutter _cutter = new(bay.Ship);

    /// <summary>Sorts a plate, a dry part and a drained part of the wreck. It does nothing with no wreck.</summary>
    public void Sort()
    {
        if (bay.Ship.Shown)
        {
            SortPlate();
            SortDryPart();
            SortWetPart();
        }
    }

    private void SortPlate()
    {
        if (_cutter.CutFree(part => part.Kind == PartKind.Plate) is { } plate)
        {
            var material = plate.Composition.MaxBy(entry => entry.Mass)!.MaterialId;
            Place(plate, Point(point => point.MaterialId == material), Vector3.Zero);
        }
    }

    private void SortDryPart()
    {
        if (_cutter.CutFree(part => part.Kind == PartKind.Component && part.Fluids.Count == 0) is { } dry)
        {
            Place(dry, Point(point => point.Kind == DropKind.PartsRack), Shelf);
        }
    }

    private void SortWetPart()
    {
        if (_cutter.CutFree(part => part.Kind == PartKind.Component && part.Fluids.Count > 0) is not { } wet)
        {
            return;
        }

        var drained = Draining.Drain(bay.Ship.Graph, wet.Id);
        bay.Ship.Apply(drained);
        bay.Drops.Tanks.Pump(drained.Fluids);
        Place(wet, Point(point => point.Kind == DropKind.PartsRack), -Shelf);
    }

    // Found by what each point takes, not by its id, so the stock follows a sorting file that renames its points.
    private DropPoint? Point(Func<DropPoint, bool> fits) =>
        bay.Drops.Reports.Select(report => report.Point).FirstOrDefault(fits);

    // Moves the free piece that carries the part so its centre of mass is at the point's centre plus the offset.
    private void Place(Part part, DropPoint? point, Vector3 offset)
    {
        if (point is null)
        {
            return;
        }

        var body = (RigidBody3D)bay.Ship.Bodies.Of(part.Id);
        var target = point.Center.ToGodot() + offset;
        body.GlobalPosition += bay.Drops.ToGlobal(target) - bay.Drops.ToGlobal(PieceBodies.CenterIn(bay.Drops, body));
        body.LinearVelocity = Vector3.Zero;
        body.AngularVelocity = Vector3.Zero;
    }
}
