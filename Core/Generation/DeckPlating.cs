using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

// ASSUMPTION: the cargo deck has open channels over the pipes, so the fuel main under it shows from inside.
/// <summary>Floors a bay: one deck plate, or three with an open channel between them on each side.</summary>
internal static class DeckPlating
{
    public static void Add(ShipDraft draft, HullPlan plan, RoomBay bay)
    {
        foreach (var strip in Strips(bay.Room))
        {
            var id = bay.Id(strip.Name);
            var box = bay.Along(new(strip.Left, plan.DeckBottom), new(strip.Right, plan.DeckLevel));
            draft.Add(Stock.Plate(plan, id, box));
            foreach (var ring in bay.Rings)
            {
                draft.Seam(JointKind.Bolt, ring.Floor, id);
            }
        }
    }

    /// <summary>The ids of the deck plates of <paramref name="bay"/>.</summary>
    public static IEnumerable<string> Ids(RoomBay bay) => Strips(bay.Room).Select(strip => bay.Id(strip.Name));

    private static IReadOnlyList<DeckStrip> Strips(Room room) => room.Shape.Trench is { } trench
        ?
        [
            new("deck", -trench.From, trench.From),
            new("deck-port", -room.Inner, -trench.To),
            new("deck-starboard", trench.To, room.Inner),
        ]
        : [new("deck", -room.Inner, room.Inner)];
}
