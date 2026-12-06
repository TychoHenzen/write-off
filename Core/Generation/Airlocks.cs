using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>Builds the airlock of every crewed module, with a wall above its mouth in the room's side.</summary>
internal static class Airlocks
{
    public static void Add(ShipDraft draft, HullPlan plan)
    {
        foreach (var bay in plan.Rooms.SelectMany(room => room.Bays).Where(bay => bay.HasAirlock))
        {
            var space = new AirlockSpace(plan, bay);
            Shell(draft, space);
            AirlockEnds.Add(draft, space);
        }
    }

    private static void Shell(ShipDraft draft, AirlockSpace space)
    {
        var (plan, bay) = (space.Plan, space.Bay);
        var skin = space.Inboard + plan.Thickness;
        var above = bay.Along(new(space.Inboard, space.Top), new(skin, bay.Room.RoofTop));
        var floor = bay.Along(new(space.Inboard, plan.FloorBottom), new(space.Outboard, plan.DeckLevel));
        var ceiling = bay.Along(new(space.Inboard, space.Ceiling), new(space.Outboard, space.Top));
        draft.Add(Stock.Plate(plan, space.Id("upper"), above));
        draft.Add(Stock.Plate(plan, space.Id("floor"), floor));
        draft.Add(Stock.Plate(plan, space.Id("ceiling"), ceiling) with { Look = AirlockEnds.Look });
        foreach (var ring in bay.Rings)
        {
            draft.Seam(JointKind.Bolt, ring.Post(1), space.Id("upper"));
            draft.Seam(JointKind.Bolt, ring.Floor, space.Id("floor"));
            draft.Seam(JointKind.Bolt, ring.Post(1), space.Id("ceiling"));
        }
    }
}
