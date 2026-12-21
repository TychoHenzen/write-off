using System.Numerics;
using WriteOff.Core.Geometry;

namespace WriteOff.Core.Generation;

/// <summary>
/// The inside of every room and airlock of a generated ship: within its frames, or out to the plates around it.
/// </summary>
internal static class RoomSpaces
{
    // ASSUMPTION: an airlock counts as a room of its own, because a sign names it as it does every room.
    public static IReadOnlyList<Box> Of(HullPlan plan) =>
        [.. plan.AllRooms.Select(room => Inside(plan, room)), .. Airlocks(plan)];

    /// <summary>
    /// Each room out to the inner faces of its hull plates and roof, down to the top of its deck, and each airlock. No
    /// plate closes the hull under a deck, so the space there is open to space.
    /// </summary>
    public static IReadOnlyList<Box> Plated(HullPlan plan) =>
        [.. plan.AllRooms.Select(room => Plated(plan, room)), .. Airlocks(plan)];

    /// <summary>
    /// Those rooms of <see cref="Plated(HullPlan)"/> that still hold their air, where <paramref name="air"/> gives the
    /// air of each room, those of the spine front to back and then the pods.
    /// </summary>
    // ASSUMPTION: no airlock holds air, because a ship's condition draws the air of its module rooms only.
    public static IReadOnlyList<Box> Pressurised(HullPlan plan, IReadOnlyList<RoomAir> air) =>
        [.. plan.AllRooms.Where(room => air[room.Index] == RoomAir.Pressurised).Select(room => Plated(plan, room))];

    private static IEnumerable<Box> Airlocks(HullPlan plan) => plan.Rooms.SelectMany(room => room.Bays)
        .Where(bay => bay.HasAirlock).Select(bay => Inside(new AirlockSpace(plan, bay)));

    private static Box Inside(HullPlan plan, Room room) => Across(plan, room, new(room.Inner, room.RoofBottom));

    private static Box Plated(HullPlan plan, Room room) => Across(plan, room, new(room.Outer, room.RoofTop));

    // From the top of the deck at the room's front wall out to the half width and up to the height of corner, at its
    // rear wall.
    private static Box Across(HullPlan plan, Room room, Vector2 corner) =>
        Box.Around(
        [
            new Vector3(room.Across - corner.X, plan.DeckLevel, room.Fore),
            new Vector3(room.Across + corner.X, corner.Y, room.Aft),
        ]);

    // Its floor, ceiling, end walls and hatch bound an airlock, so one box serves for it both ways.
    private static Box Inside(AirlockSpace space)
    {
        var thickness = space.Plan.Thickness;
        var low = new Vector3(space.Inboard, space.Plan.DeckLevel, space.Bay.From + thickness);
        var high = new Vector3(space.Outboard - thickness, space.Ceiling, space.Bay.To - thickness);
        return Box.Around([low, high]);
    }
}
