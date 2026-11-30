using System.Linq;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Smoke;

/// <summary>
/// What the drop point check needs from the bay: each drop point's report, and free pieces put in place.
/// </summary>
public static class DropSmoke
{
    /// <summary>The report of the drop point with this id, as of the last physics frame.</summary>
    public static T Report<T>(BreakingBay bay, string point)
        where T : DropReport => (T)bay.Drops.Reports.First(report => report.Point.Id == point);

    /// <summary>The centre of the drop point with this id, in the bay's frame.</summary>
    public static Vector3 Center(BreakingBay bay, string point) =>
        Report<DropReport>(bay, point).Point.Center.ToGodot();

    /// <summary>The centre of mass of the free piece carrying <paramref name="part"/>, in the bay's frame.</summary>
    public static Vector3 CenterOf(BreakingBay bay, PartId part)
    {
        var body = (RigidBody3D)bay.Ship.BodyOf(part);
        return bay.Drops.ToLocal(body.GlobalTransform * body.CenterOfMass);
    }

    /// <summary>
    /// Moves the free piece that carries <paramref name="part"/> so its centre of mass is at <paramref name="target"/>,
    /// in the bay's frame, and stops it there.
    /// </summary>
    public static RigidBody3D Place(BreakingBay bay, PartId part, Vector3 target)
    {
        var body = (RigidBody3D)bay.Ship.BodyOf(part);
        body.GlobalPosition += bay.Drops.ToGlobal(target) - bay.Drops.ToGlobal(CenterOf(bay, part));
        body.LinearVelocity = Vector3.Zero;
        body.AngularVelocity = Vector3.Zero;
        return body;
    }

    /// <summary>What the parts rack takes, then what it refuses, on one line.</summary>
    public static string Rack(BreakingBay bay)
    {
        var rack = Report<RackReport>(bay, "parts_rack");
        return $"{string.Join(", ", rack.Taken)} | {string.Join(", ", rack.Refused)}";
    }
}
