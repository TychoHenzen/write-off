using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Bay;

/// <summary>
/// What the debug input <c>dev_hopper_scrap</c> does: it cuts parts of the wreck in the jaws free, as the cutter
/// would, and tips them into the shredder's hopper, so a capture or a smoke check can sleep on scrap that waits there.
/// It takes a part mostly of ferrous, one mostly of light alloy and another of ferrous. A part whose joints are live
/// stays where it is.
/// </summary>
public sealed class DevHopper(BreakingBay bay)
{
    // The main material of each part it tips in, and how far apart they lie along the hopper, in metres.
    private static readonly string[] Mains = ["ferrous", "light_alloy", "ferrous"];
    private const float Spacing = 2.4f;

    /// <summary>Tips the parts into the hopper. It does nothing with no wreck.</summary>
    public void Fill()
    {
        if (!bay.Ship.Shown)
        {
            return;
        }

        var cutter = new PartCutter(bay.Ship);
        var tipped = new List<PartId>();
        for (var at = 0; at < Mains.Length; at++)
        {
            var main = Mains[at];
            var part = cutter.CutFree(each => !tipped.Contains(each.Id) && MainOf(each) == main);
            if (part is not null)
            {
                tipped.Add(part.Id);
                Place(part, Vector3.Back * Spacing * (at - 1));
            }
        }
    }

    private static string? MainOf(Part part) => part.Composition.MaxBy(entry => entry.Mass)?.MaterialId;

    // Moves the free piece that carries the part so its centre of mass is above the hopper's centre plus the offset.
    private void Place(Part part, Vector3 offset)
    {
        var point = bay.Drops.Reports.Select(report => report.Point).First(each => each.Kind == DropKind.Shredder);
        var body = (RigidBody3D)bay.Ship.Bodies.Of(part.Id);
        bay.Ship.Bodies.Free.Wake(body);
        var target = point.Center.ToGodot() + offset;
        var centre = bay.Drops.ToGlobal(PieceBodies.CenterIn(bay.Drops, body));
        var moved = body.GlobalPosition + bay.Drops.ToGlobal(target) - centre;
        Teleport.Body(body, new Transform3D(body.GlobalBasis, moved));
        body.LinearVelocity = Vector3.Zero;
        body.AngularVelocity = Vector3.Zero;
    }
}
