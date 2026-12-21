using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Materials;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>The keel, and every room's rings, those on the spine welded to it.</summary>
internal static class Frames
{
    public const string Keel = "keel";

    public static void Add(ShipDraft draft, HullPlan plan)
    {
        draft.Add(KeelBeam(plan));
        foreach (var ring in plan.AllRooms.SelectMany(room => room.Rings))
        {
            Raise(draft, plan, ring);
            Weld(draft, ring);
        }
    }

    private static PartDefinition KeelBeam(HullPlan plan)
    {
        var (size, length) = (plan.Tunables.Keel.Size, plan.Stats.Length);
        var low = new Vector3(-size / 2, plan.FloorBottom - size, -length / 2);
        var box = Box.Around([low, new Vector3(size / 2, plan.FloorBottom, length / 2)]);
        var mass = plan.Tunables.Keel.MassPerMetre * length;
        var beam = Stock.Part(PartKind.Frame, Keel, box);
        return beam with { Materials = [MaterialMass.Of(plan.Stats.FrameMaterial, mass)] };
    }

    private static void Raise(ShipDraft draft, HullPlan plan, RingFrame ring)
    {
        var room = ring.Room;
        var floor = ring.Across(new(-room.Outer, plan.FloorBottom), new(room.Outer, plan.DeckBottom));
        draft.Add(Stock.Frame(plan, ring.Floor, floor));
        foreach (var side in ShipSides.Both)
        {
            var post = ring.Across(new(side * room.Inner, plan.DeckBottom), new(side * room.Outer, room.RoofBottom));
            draft.Add(Stock.Frame(plan, ring.Post(side), post));
        }

        var roof = ring.Across(new(-room.Outer, room.RoofBottom), new(room.Outer, room.RoofTop));
        draft.Add(Stock.Frame(plan, ring.Roof, roof) with { Signs = RoomSigns.On(plan, ring) });
    }

    private static void Weld(ShipDraft draft, RingFrame ring)
    {
        // A pod's rings hang from the clamps, which PodMounts adds.
        if (ring.Room.OnSpine)
        {
            draft.Join(JointKind.Weld, Keel, ring.Floor);
        }

        foreach (var side in ShipSides.Both)
        {
            draft.Join(JointKind.Weld, ring.Floor, ring.Post(side));
            draft.Join(JointKind.Weld, ring.Post(side), ring.Roof);
        }
    }
}
