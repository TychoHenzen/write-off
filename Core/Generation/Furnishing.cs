using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>Stands each module's things on its deck, or bolts them behind the stern wall.</summary>
internal static class Furnishing
{
    public static void Add(ShipDraft draft, HullPlan plan)
    {
        var fixtures = plan.Rooms
            .SelectMany(room => room.Shape.Props.Select((prop, at) => new Fixture(room, prop, at)));
        foreach (var fixture in fixtures)
        {
            Place(draft, plan, fixture);
        }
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
