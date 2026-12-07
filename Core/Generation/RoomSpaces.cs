using System.Numerics;
using WriteOff.Core.Geometry;

namespace WriteOff.Core.Generation;

/// <summary>The inside of every room and airlock of a generated ship.</summary>
internal static class RoomSpaces
{
    // ASSUMPTION: an airlock counts as a room of its own, because a sign names it as it does every room.
    public static IReadOnlyList<Box> Of(HullPlan plan) =>
        [
            .. plan.Rooms.Select(room => Inside(plan, room)),
            .. plan.Rooms.SelectMany(room => room.Bays).Where(bay => bay.HasAirlock)
                .Select(bay => Inside(new AirlockSpace(plan, bay))),
        ];

    private static Box Inside(HullPlan plan, Room room) => Box.Around(
    [
        new Vector3(-room.Inner, plan.DeckLevel, room.Fore),
        new Vector3(room.Inner, room.RoofBottom, room.Aft),
    ]);

    private static Box Inside(AirlockSpace space)
    {
        var thickness = space.Plan.Thickness;
        var low = new Vector3(space.Inboard, space.Plan.DeckLevel, space.Bay.From + thickness);
        var high = new Vector3(space.Outboard - thickness, space.Ceiling, space.Bay.To - thickness);
        return Box.Around([low, high]);
    }
}
