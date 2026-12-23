using System.Linq;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Smoke;

/// <summary>
/// What the drop point checks need from the bay: each drop point's report, free pieces put in place, and the bodies in
/// the fields.
/// </summary>
public static class DropSmoke
{
    /// <summary>The report of the drop point with this id, as of the last physics frame.</summary>
    public static T Report<T>(BreakingBay bay, string point)
        where T : DropReport => (T)bay.Drops.Reports.First(report => report.Point.Id == point);

    /// <summary>
    /// Checks that the bodies the fields keep from their signals are the bodies the engine finds in them, so a body
    /// that leaves a field, or the scene, leaves its list. <paramref name="when"/> names the moment in the message.
    /// </summary>
    public static void ExpectFieldBodies(BreakingBay bay, string when)
    {
        // The shredder's field takes nothing until the station builds one, and the engine refuses to list its bodies.
        var fields = bay.Drops.GetChildren().OfType<Area3D>().Where(field => field.Monitoring);
        var found = fields.SelectMany(field => field.GetOverlappingBodies());
        var same = found.OfType<RigidBody3D>().ToHashSet().SetEquals(bay.Drops.Caught());
        SmokeChecks.ExpectEqual(same, true, $"whether the fields hold the bodies the engine finds in them {when}");
    }

    /// <summary>Checks that the sign of the drop point with this id reads what the point's report says.</summary>
    public static void ExpectSign(BreakingBay bay, string point)
    {
        var sign = bay.Drops.GetNode<Label3D>($"{point}_sign").Text;
        SmokeChecks.ExpectEqual(sign, Report<DropReport>(bay, point).Text, $"the sign of the {point}");
    }

    /// <summary>
    /// Checks that the sign of the drop point with this id reads its report, and that the sign shows
    /// <paramref name="lines"/>.
    /// </summary>
    public static void ExpectSignShows(BreakingBay bay, string point, string lines)
    {
        ExpectSign(bay, point);
        var sign = bay.Drops.GetNode<Label3D>($"{point}_sign").Text;
        SmokeChecks.ExpectEqual(sign.Contains(lines), true, $"whether the sign of the {point} shows {lines}: {sign}");
    }

    /// <summary>The centre of the drop point with this id, in the bay's frame.</summary>
    public static Vector3 Center(BreakingBay bay, string point) =>
        Report<DropReport>(bay, point).Point.Center.ToGodot();

    /// <summary>The centre of mass of the free piece carrying <paramref name="part"/>, in the bay's frame.</summary>
    public static Vector3 CenterOf(BreakingBay bay, PartId part) =>
        PieceBodies.CenterIn(bay.Drops, (RigidBody3D)bay.Ship.Bodies.Of(part));

    /// <summary>
    /// Moves the free piece that carries <paramref name="part"/> so its centre of mass is at <paramref name="target"/>,
    /// in the bay's frame, and stops it there.
    /// </summary>
    public static RigidBody3D Place(BreakingBay bay, PartId part, Vector3 target)
    {
        var body = (RigidBody3D)bay.Ship.Bodies.Of(part);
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
