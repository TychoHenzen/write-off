using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>Skins every bay: side plates, a roof and a deck, each bolted to the rings at its ends.</summary>
internal static class Plating
{
    public static void Add(ShipDraft draft, HullPlan plan)
    {
        foreach (var bay in plan.Rooms.SelectMany(room => room.Bays))
        {
            foreach (var side in ShipSides.Both.Where(side => side < 0 || !bay.HasAirlock))
            {
                Side(draft, plan, new HullSide(bay, side));
            }

            Roof(draft, plan, bay);
            DeckPlating.Add(draft, plan, bay);
        }
    }

    private static void Side(ShipDraft draft, HullPlan plan, HullSide side)
    {
        var (bay, sign) = (side.Bay, side.Sign);
        var id = bay.Id($"hull-{ShipSides.Name(sign)}");
        var (inner, outer) = (bay.Room.Outer, bay.Room.Outer + plan.Thickness);
        var box = bay.Along(new(sign * inner, plan.FloorBottom), new(sign * outer, bay.Room.RoofTop));
        draft.Add(Stock.Plate(plan, id, box));
        foreach (var ring in bay.Rings)
        {
            draft.Seam(JointKind.Bolt, ring.Post(sign), id);
        }
    }

    private static void Roof(ShipDraft draft, HullPlan plan, RoomBay bay)
    {
        var room = bay.Room;
        var id = bay.Id("roof");
        var box = bay.Along(new(-room.Outer, room.RoofTop), new(room.Outer, room.RoofTop + plan.Thickness));
        draft.Add(Stock.Plate(plan, id, box));
        foreach (var ring in bay.Rings)
        {
            draft.Seam(JointKind.Bolt, ring.Roof, id);
        }
    }
}
