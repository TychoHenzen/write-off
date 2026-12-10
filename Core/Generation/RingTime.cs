using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>
/// Leaves the marks of a hauler's years adrift in the ring on the plates that face space and on its pipes.
/// </summary>
internal static class RingTime
{
    public static ShipDefinition Mark(ShipDefinition ship, HullPlan plan)
    {
        var inside = Inside(plan).ToHashSet(StringComparer.Ordinal);
        return ship with { Parts = [.. ship.Parts.Select(part => Age(part, inside))] };
    }

    private static PartDefinition Age(PartDefinition part, HashSet<string> inside)
    {
        if (FacesSpace(part, inside))
        {
            // ASSUMPTION: ice crusts over the pitting, because the crust forms on a hull that is already pitted.
            return Add(part, PartMark.Pitted, PartMark.IceCrust);
        }

        return IsPipe(part) ? Add(part, PartMark.FrozenLeak) : part;
    }

    private static bool FacesSpace(PartDefinition part, HashSet<string> inside) =>
        part.Kind == PartKind.Plate && !inside.Contains(part.Id);

    // ASSUMPTION: the years adrift split every pipe and froze what leaked out, because nothing yet says which lines
    // leaked.
    // Only fuel and coolant lines run as pipes, so these are the fuel and coolant pipes.
    private static bool IsPipe(PartDefinition part) =>
        part.Look.StartsWith(Pipes.LookPrefix, StringComparison.Ordinal);

    private static PartDefinition Add(PartDefinition part, params PartMark[] marks) =>
        part with { Marks = [.. part.Marks, .. marks] };

    // Only the decks and the walls between rooms stand inside the hull; every other plate faces space on one side.
    private static IEnumerable<string> Inside(HullPlan plan)
    {
        var decks = plan.Rooms.SelectMany(room => room.Bays).SelectMany(DeckPlating.Ids);
        var walls = Enumerable.Range(1, plan.Rooms.Count - 1).Select(number => new DoorWall(plan, number));
        return decks.Concat(walls.SelectMany(Doorway.Ids));
    }
}
