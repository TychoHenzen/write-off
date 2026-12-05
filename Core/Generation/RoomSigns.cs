using System.Numerics;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

// ASSUMPTION: rooms carry their names on signs, because without them a player cannot tell which room is which.
/// <summary>
/// The signs a ring's roof beam carries: the room's name over its roof, the name of the next room over each doorway,
/// and over an airlock its name.
/// </summary>
internal static class RoomSigns
{
    public static IReadOnlyList<PartSign> On(HullPlan plan, RingFrame ring) =>
        [.. Roof(plan, ring), .. FrontDoor(plan, ring), .. RearDoor(plan, ring), .. Airlock(plan, ring)];

    private static IEnumerable<PartSign> Roof(HullPlan plan, RingFrame ring)
    {
        var room = ring.Room;
        var height = room.RoofTop + plan.Thickness + plan.Tunables.SignLift;
        var at = new Vector3(0, height, (room.Fore + room.Aft) / 2);
        return ring.IsFirst ? [new PartSign(room.Name, at, SignFacing.Up)] : [];
    }

    private static IEnumerable<PartSign> FrontDoor(HullPlan plan, RingFrame ring)
    {
        var room = ring.Room;
        var at = new Vector3(0, DoorSignHeight(plan, room), room.Fore + (plan.Thickness / 2));
        return ring.IsFirst && room.Index > 0
            ? [new PartSign(plan.Rooms[room.Index - 1].Name, at, SignFacing.Aft)]
            : [];
    }

    private static IEnumerable<PartSign> RearDoor(HullPlan plan, RingFrame ring)
    {
        var room = ring.Room;
        var at = new Vector3(0, DoorSignHeight(plan, room), room.Aft - (plan.Thickness / 2));
        return ring.IsLast && room.Index + 1 < plan.Rooms.Count
            ? [new PartSign(plan.Rooms[room.Index + 1].Name, at, SignFacing.Fore)]
            : [];
    }

    private static IEnumerable<PartSign> Airlock(HullPlan plan, RingFrame ring)
    {
        var room = ring.Room;
        var space = new AirlockSpace(plan, room.Bays[^1]);
        var middle = (space.Bay.From + space.Bay.To) / 2;
        // Over the airlock's outer end, so the sign keeps clear of the module's side wall.
        var at = new Vector3(space.Outboard, space.Top + plan.Tunables.SignLift, middle);
        return ring.IsLast && room.Module.HasAirlock ? [new PartSign("Airlock", at, SignFacing.Up)] : [];
    }

    // Halfway up the lintel, below the room's roof beam.
    private static float DoorSignHeight(HullPlan plan, Room room) =>
        (plan.DeckLevel + plan.Tunables.Door.Height + room.RoofBottom) / 2;
}
