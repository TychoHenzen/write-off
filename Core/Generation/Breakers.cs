using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>A breaker on the wall behind a doorway, above the turn the power cable takes there.</summary>
internal static class Breakers
{
    public static void Add(ShipDraft draft, HullPlan plan, FittingMount mount)
    {
        var rear = plan.Rooms[mount.Fitting.Aft];
        var power = plan.Tunables.Lines.Power;
        var side = MathF.Sign(power.Offset);
        var size = plan.Tunables.Fittings.Breaker.Size;
        var inner = side * plan.Tunables.Door.Width / 2;
        var bottom = plan.DeckLevel + power.Height + (power.Size / 2);
        var low = new Vector3(inner, bottom, rear.Fore);
        var high = new Vector3(inner + (side * size.X), bottom + size.Y, rear.Fore + size.Z);
        var part = Stock.Part(PartKind.Component, mount.Id, Box.Around([low, high]));
        draft.Add(part with { Materials = plan.Tunables.Fittings.Breaker.Materials, Look = "breaker" });
        draft.Join(JointKind.Clip, CableTurns.FrontId(new LineStretch(NetworkKind.Power, rear)), mount.Id);
        draft.Seam(JointKind.Bolt, DoorWall.Name(mount.Fitting.Aft, ShipSides.Name(side)), mount.Id);
    }
}
