using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>Leaves the marks of a fire on the panels and the cables of each room it burned in.</summary>
internal static class Scorching
{
    // ASSUMPTION: a fire burns every room of the kind of module it happened in, because an event names a kind of
    // module and not a room, and it scorches the room's plates and melts its cables' insulation, because the GDD
    // names scorched panels and melted cable insulation.
    public static ShipDefinition Mark(ShipDefinition ship, HullPlan plan, IReadOnlyList<ServiceEvent> history)
    {
        var burnt = plan.AllRooms.Where(room => history.Any(served => IsFireIn(served, room))).ToList();
        return ship with { Parts = [.. ship.Parts.Select(part => burnt.Aggregate(part, Burn))] };
    }

    private static bool IsFireIn(ServiceEvent served, Room room) =>
        served.Kind == ServiceEventKind.Fire && served.Module == room.Module.Kind;

    private static PartDefinition Burn(PartDefinition part, Room room)
    {
        if (IsPanelOf(part, room))
        {
            return part with { Marks = [PartMark.Scorched] };
        }

        return IsCableOf(part, room) ? part with { Marks = [PartMark.MeltedInsulation] } : part;
    }

    // The generator's ids say which room a part is in: a plate's starts with the room's, a cable's ends with it.
    private static bool IsPanelOf(PartDefinition part, Room room) =>
        part.Kind == PartKind.Plate && part.Id.StartsWith($"{room.Id}-", StringComparison.Ordinal);

    private static bool IsCableOf(PartDefinition part, Room room) =>
        part.Look.StartsWith("cable-", StringComparison.Ordinal) &&
        part.Id.EndsWith($"-{room.Id}", StringComparison.Ordinal);
}
