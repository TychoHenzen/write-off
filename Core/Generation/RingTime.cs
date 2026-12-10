using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>Leaves the marks of a hauler's years adrift in the ring on the plates that face space.</summary>
internal static class RingTime
{
    public static ShipDefinition Mark(ShipDefinition ship, HullPlan plan)
    {
        var inside = Inside(plan).ToHashSet(StringComparer.Ordinal);
        return ship with { Parts = [.. ship.Parts.Select(part => FacesSpace(part, inside) ? Weather(part) : part)] };
    }

    private static bool FacesSpace(PartDefinition part, HashSet<string> inside) =>
        part.Kind == PartKind.Plate && !inside.Contains(part.Id);

    // ASSUMPTION: ice crusts over the pitting, because the crust forms on a hull that is already pitted.
    private static PartDefinition Weather(PartDefinition part) =>
        part with { Marks = [.. part.Marks, PartMark.Pitted, PartMark.IceCrust] };

    // Only the decks and the walls between rooms stand inside the hull; every other plate faces space on one side.
    private static IEnumerable<string> Inside(HullPlan plan)
    {
        var decks = plan.Rooms.SelectMany(room => room.Bays).SelectMany(DeckPlating.Ids);
        var walls = Enumerable.Range(1, plan.Rooms.Count - 1).Select(number => new DoorWall(plan, number));
        return decks.Concat(walls.SelectMany(Doorway.Ids));
    }
}
