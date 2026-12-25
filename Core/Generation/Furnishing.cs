using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>
/// Furnishes each module from one of its room kits, picked by the ship's seed among the kits for its maker and class,
/// or for the maker of a refitted module, and stands each thing of the kit on its deck or bolts it behind the stern
/// wall. A thing that belongs to a crew member stands only when the ship carried that many crew. Each thing on a
/// deck moves a seeded way along its room, one after another, where the hull and the other things leave it room.
/// </summary>
internal static class Furnishing
{
    // The row of noise points the kit roll reads, apart from every other seeded roll: the point (room, row, 0).
    private const int KitRow = 3;

    public static void Add(ShipDraft draft, HullPlan plan)
    {
        var fixtures = plan.AllRooms
            .SelectMany(room => Kit(room, plan).Props.Select((prop, at) => new Fixture(room, prop, at)))
            .Where(fixture => fixture.Prop.Crew <= plan.Crew)
            .ToList();
        for (var at = 0; at < fixtures.Count; at++)
        {
            // The things still to come stand at their kit's places until their turn, so this one keeps clear of them.
            var waiting = fixtures.Skip(at + 1).Select(fixture => fixture.Home(plan));
            Place(draft, plan, new Standing(fixtures[at], fixtures[at].Stand(plan, draft.Boxes.Concat(waiting))));
        }
    }

    private static KitTunables Kit(Room room, HullPlan plan)
    {
        var kits = room.Shape.KitsFor(room.Module.Maker ?? plan.Stats.Maker, plan.Stats.Class);
        return kits[SeedRoll.Below(kits.Count, plan.Seed, new Vector3(room.Index, KitRow, 0))];
    }

    private static void Place(ShipDraft draft, HullPlan plan, Standing thing)
    {
        var (fixture, box) = thing;
        var prop = fixture.Prop;
        var part = Stock.Part(PartKind.Component, fixture.Id, box);
        draft.Add(part with { Materials = prop.Materials, Fluids = prop.Fluids, Look = prop.Look });
        var under = new Vector3(box.Center.X, plan.DeckLevel - (plan.Thickness / 2), box.Center.Z);
        var host = prop.Mount == PropMount.Stern ? fixture.Room.RearWall : draft.PlateAt(under);
        draft.Seam(
            JointKind.Bolt,
            host ?? throw new InvalidDataException($"{fixture.Id} stands over no deck plate"),
            fixture.Id);
        if (prop.Look == CabinDoors.CabinLook)
        {
            CabinDoors.Add(draft, plan, fixture, box);
        }
    }

    private readonly record struct Standing(Fixture Fixture, Box Box);
}
