using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>
/// Furnishes each module from one of its room kits, picked by the ship's seed among the kits for its maker and class,
/// and stands each thing of the kit on its deck or bolts it behind the stern wall. A thing that belongs to a crew
/// member stands only when the ship carried that many crew.
/// </summary>
internal static class Furnishing
{
    public static void Add(ShipDraft draft, HullPlan plan)
    {
        var fixtures = plan.Rooms
            .SelectMany(room => Kit(room, plan).Props.Select((prop, at) => new Fixture(room, prop, at)))
            .Where(fixture => fixture.Prop.Crew <= plan.Crew);
        foreach (var fixture in fixtures)
        {
            Place(draft, plan, fixture);
        }
    }

    private static KitTunables Kit(Room room, HullPlan plan)
    {
        var kits = room.Shape.KitsFor(plan.Stats);
        return kits[SeedRoll.Below(kits.Count, plan.Seed, new Vector3(room.Index, 1, 0))];
    }

    private static void Place(ShipDraft draft, HullPlan plan, Fixture fixture)
    {
        var prop = fixture.Prop;
        var center = fixture.Center(plan);
        var part = Stock.Part(PartKind.Component, fixture.Id, new Box(center, prop.Size));
        draft.Add(part with { Materials = prop.Materials, Fluids = prop.Fluids, Look = prop.Look });
        var under = new Vector3(center.X, plan.DeckLevel - (plan.Thickness / 2), center.Z);
        var host = prop.Mount == PropMount.Stern ? Walls.Stern : draft.PlateAt(under);
        draft.Seam(
            JointKind.Bolt,
            host ?? throw new InvalidDataException($"{fixture.Id} stands over no deck plate"),
            fixture.Id);
    }
}
