using System.Linq;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Bay;

/// <summary>
/// What the debug input <c>dev_bank_on_bench</c> does: it cuts the wreck's battery bank free and lays it on the
/// workshop bench, as a player who pulled it out and carried it there would have.
/// </summary>
public sealed class BankToBench(BreakingBay bay)
{
    /// <summary>Lays a battery bank of the wreck in the jaws on the bench. It does nothing without one.</summary>
    public void Move()
    {
        if (!bay.Ship.Shown)
        {
            return;
        }

        var bank = new PartCutter(bay.Ship).CutFree(part => WorkshopReport.Takes(new Piece([part])));
        var point = bay.Drops.Reports.First(report => report.Point.Kind == DropKind.WorkshopBench).Point;
        if (bank is null)
        {
            return;
        }

        var body = (RigidBody3D)bay.Ship.Bodies.Of(bank.Id);
        bay.Ship.Bodies.Free.Wake(body);
        // Low in the box, so the bank lies on the bench rather than over it.
        var target = bay.Drops.ToGlobal(point.Center.ToGodot() + (Vector3.Down * 1.2f));
        var moved = body.GlobalPosition + target - bay.Drops.ToGlobal(PieceBodies.CenterIn(bay.Drops, body));
        Teleport.Body(body, new Transform3D(body.GlobalBasis, moved));
        body.LinearVelocity = Vector3.Zero;
        body.AngularVelocity = Vector3.Zero;
    }
}
