using System;
using System.Linq;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Bay;

/// <summary>
/// What the debug input <c>dev_bank_on_bench</c> does: it cuts the wreck's battery bank free and lays it on the
/// workshop bench, as a player who pulled it out and carried it there would have. <see cref="MoveCore"/> does the same
/// for the wreck's data core, and <see cref="Lay"/> and <see cref="Place"/> for any part and any drop point.
/// </summary>
public sealed class BankToBench(BreakingBay bay)
{
    /// <summary>Lays a battery bank of the wreck in the jaws on the bench. It does nothing without one.</summary>
    public void Move() => Lay(part => WorkshopReport.Takes(new Piece([part])), DropKind.WorkshopBench);

    /// <summary>Lays the data core of the wreck in the jaws on the bench. It does nothing without one.</summary>
    public void MoveCore() => Lay(Computers.IsDataCore, DropKind.WorkshopBench);

    /// <summary>Cuts the wanted part of the wreck free and lays it in the drop point <paramref name="at"/>.</summary>
    public void Lay(Func<Part, bool> wanted, DropKind at)
    {
        if (bay.Ship.Shown && new PartCutter(bay.Ship).CutFree(wanted) is { } piece)
        {
            Place(piece.Id, at);
        }
    }

    /// <summary>Places the free piece <paramref name="id"/> low in the drop point <paramref name="at"/>.</summary>
    public void Place(PartId id, DropKind at)
    {
        var point = bay.Drops.Reports.First(report => report.Point.Kind == at).Point;
        var body = (RigidBody3D)bay.Ship.Bodies.Of(id);
        bay.Ship.Bodies.Free.Wake(body);
        // Low in the box, so the piece lies on the bench rather than over it.
        var target = bay.Drops.ToGlobal(point.Center.ToGodot() + (Vector3.Down * 1.2f));
        var moved = body.GlobalPosition + target - bay.Drops.ToGlobal(PieceBodies.CenterIn(bay.Drops, body));
        Teleport.Body(body, new Transform3D(body.GlobalBasis, moved));
        body.LinearVelocity = Vector3.Zero;
        body.AngularVelocity = Vector3.Zero;
    }
}
