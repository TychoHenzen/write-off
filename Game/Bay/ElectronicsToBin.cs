using System.Linq;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Bay;

/// <summary>
/// What the debug inputs of <see cref="TearDevKeys"/> that fill the electronics bin do: empty the bin, lay one part on
/// the strip bench, let the real bench strip it, then drop the block of electronics it leaves into the bin. The part is
/// cut free first when joints still hold it. The bench takes its own time, so the block follows a few hundred physics
/// frames after the key.
/// </summary>
public sealed class ElectronicsToBin(ShipView ship, DropPoints drops)
{
    private const string Bench = "strip_bench";
    private const string Bin = "electronics_bin";
    private const string Electronics = "electronics";

    private PartId? _stripping;

    /// <summary>
    /// Empties the electronics bin and lays <paramref name="part"/> on the bench, <paramref name="beside"/> metres from
    /// its middle. It does nothing when the ship has no such part, or when cutting it free would be live.
    /// </summary>
    public void Strip(PartId part, Vector3 beside)
    {
        if (!ship.Shown || !ship.Graph.Has(part) || !Free(part))
        {
            return;
        }

        EmptyBin();
        Place(part, CenterOf(Bench) + beside);
        _stripping = part;
    }

    /// <summary>Drops the electronics into the bin on the first frame after the bench has stripped the part.</summary>
    public void Step()
    {
        if (_stripping is not { } whole || ship.Graph.Has(whole))
        {
            return;
        }

        _stripping = null;
        var block = ship.Graph.Parts.FirstOrDefault(part =>
            part.StrippedFrom == whole && part.Composition[0].MaterialId == Electronics);
        if (block is not null)
        {
            Place(block.Id, CenterOf(Bin));
        }
    }

    // A part that no joint holds is free already. Otherwise the cutter frees it, unless a joint is live.
    private bool Free(PartId part) => ship.Graph.JointsOf(part).Count == 0
        || new PartCutter(ship).CutFree(each => each.Id == part) is not null;

    private void EmptyBin()
    {
        var box = drops.Reports.First(report => report.Point.Id == Bin).Point.Box;
        var inside = drops.Caught().Where(body => box.Contains(PieceBodies.CenterIn(drops, body).ToNumerics()));
        ship.Discard(inside.ToList());
    }

    private Vector3 CenterOf(string point) =>
        drops.Reports.First(report => report.Point.Id == point).Point.Center.ToGodot();

    // Moves the free piece that carries the part so its centre of mass is at the target, in the bay's frame. Jolt
    // holds a body in the space where it was, or sweeps it, when code sets its transform there, so it leaves the space.
    private void Place(PartId part, Vector3 target)
    {
        var body = (RigidBody3D)ship.Bodies.Of(part);
        ship.Bodies.Free.Wake(body);
        var moved = body.GlobalPosition + drops.ToGlobal(target) - drops.ToGlobal(PieceBodies.CenterIn(drops, body));
        Teleport.Body(body, new Transform3D(body.GlobalBasis, moved));
        body.LinearVelocity = Vector3.Zero;
        body.AngularVelocity = Vector3.Zero;
    }
}
