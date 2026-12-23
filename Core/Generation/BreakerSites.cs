using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>
/// The places a breaker goes, always above the power cable: where two modules join, on the wall behind the doorway
/// above the turn the cable takes there; inside one module, on the side wall halfway along it; at a pod's clamp, on
/// the outside of the host's side plate above the pod's power feed.
/// </summary>
internal static class BreakerSites
{
    public static BreakerSite BehindDoorway(HullPlan plan, ShipFitting fitting)
    {
        var rear = plan.Rooms[fitting.Aft];
        var side = Side(plan);
        var size = plan.Tunables.Fittings.Breaker.Size;
        var low = new Vector3(side * plan.Tunables.Door.Width / 2, Bottom(plan), rear.Fore);
        var box = Box.Around([low, low + new Vector3(side * size.X, size.Y, size.Z)]);
        return new BreakerSite
        {
            Box = box,
            Cable = CableTurns.FrontId(new LineStretch(NetworkKind.Power, rear)),
            Wall = DoorWall.Name(fitting.Aft, ShipSides.Name(side)),
            LabelAt = new Vector3(box.Center.X, box.Center.Y + size.Y, rear.Fore + (plan.Thickness / 2)),
            LabelFacing = SignFacing.Aft,
            Front = PartFront.Aft,
        };
    }

    public static BreakerSite InModule(HullPlan plan, ShipFitting fitting)
    {
        var room = plan.Rooms[fitting.Aft];
        var side = Side(plan);
        var size = plan.Tunables.Fittings.Breaker.Size;
        // Its back reaches the side plate behind the posts, and it stands out from them as far as from a doorway.
        var low = new Vector3(side * (room.Inner - size.Z), Bottom(plan), room.MiddleBay.Middle - (size.X / 2));
        var box = Box.Around([low, new Vector3(side * room.Outer, low.Y + size.Y, low.Z + size.X)]);
        return new BreakerSite
        {
            Box = box,
            Cable = CableStretch.CableId(new LineStretch(NetworkKind.Power, room), CableRuns.Wall),
            Wall = Plating.SideId(room.MiddleBay, side),
            LabelAt = box.Center + (Vector3.UnitY * size.Y),
            LabelFacing = SignFacing.Tag,
        };
    }

    public static BreakerSite AtPod(HullPlan plan, int number)
    {
        var clamp = PodClamp.Of(plan, number);
        var size = plan.Tunables.Fittings.Breaker.Size;
        var (side, face) = (clamp.Side, clamp.HostFace);
        var low = new Vector3(side * face, Bottom(plan), clamp.PowerZ - (size.X / 2));
        var box = Box.Around([low, low + new Vector3(side * size.Z, size.Y, size.X)]);
        return new BreakerSite
        {
            Box = box,
            Cable = clamp.PowerFeed,
            Wall = clamp.HostPlate,
            LabelAt = box.Center + (Vector3.UnitY * size.Y),
            LabelFacing = SignFacing.Tag,
            Front = PartFront.Outward,
        };
    }

    private static int Side(HullPlan plan) => MathF.Sign(plan.Tunables.Lines.Power.Offset);

    // The breaker sits on top of the cable.
    private static float Bottom(HullPlan plan)
    {
        var power = plan.Tunables.Lines.Power;
        return plan.DeckLevel + power.Height + (power.Size / 2);
    }
}
