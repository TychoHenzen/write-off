using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>
/// Leaves the marks of a hauler's years adrift in the ring: pits and a crust of ice on its plates and frozen fluid on
/// its pipes, but none on the engine bells and the bridge windows. It records the hull's rooms and airlocks, out to the
/// plates around them, so the pits and the ice show only where a plate faces space, as <see cref="Weathering"/> says.
/// </summary>
internal static class RingTime
{
    public static ShipDefinition Mark(ShipDefinition ship, HullPlan plan) =>
        ship with { Parts = [.. ship.Parts.Select(Age)], Indoors = RoomSpaces.Plated(plan) };

    // Every plate faces space somewhere, a deck with its underside over the open belly and a wall between rooms where
    // it stands under that belly or out past a narrower room.
    private static PartDefinition Age(PartDefinition part)
    {
        // ASSUMPTION: an engine bell is hot metal and a window is glass, so no ice crusts them and the pitting would
        // hide their dark look.
        if (part.Kind == PartKind.Plate && !SkinParts.IsDark(part.Look))
        {
            // ASSUMPTION: ice crusts over the pitting, because the crust forms on a hull that is already pitted.
            return Add(part, PartMark.Pitted, PartMark.IceCrust);
        }

        return IsPipe(part) ? Add(part, PartMark.FrozenLeak) : part;
    }

    // ASSUMPTION: the years adrift split every pipe and froze what leaked out, because nothing yet says which lines
    // leaked.
    // Only fuel and coolant lines run as pipes, so these are the fuel and coolant pipes.
    private static bool IsPipe(PartDefinition part) =>
        part.Look.StartsWith(Pipes.LookPrefix, StringComparison.Ordinal);

    private static PartDefinition Add(PartDefinition part, params PartMark[] marks) =>
        part with { Marks = [.. part.Marks, .. marks] };
}
