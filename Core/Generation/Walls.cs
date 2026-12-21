using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

// ASSUMPTION: rooms are walled off from one another and the ship is closed at both ends, because nothing says
// how one module ends and the next begins.
/// <summary>
/// Closes the bow and the stern and both ends of every pod, and puts a wall with a doorway between every two rooms of
/// the spine.
/// </summary>
internal static class Walls
{
    public const string Stern = "stern-wall";

    public static void Add(ShipDraft draft, HullPlan plan)
    {
        var bow = plan.Rooms[0].Ring(0);
        Cap(draft, plan, new EndWall("bow-wall", bow, bow.Room.Fore - plan.Thickness));
        var stern = plan.Rooms[^1].Rings[^1];
        Cap(draft, plan, new EndWall(Stern, stern, stern.Room.Aft));
        for (var number = 1; number < plan.Rooms.Count; number++)
        {
            Doorway.Add(draft, new DoorWall(plan, number));
        }

        foreach (var pod in plan.Pods)
        {
            Cap(draft, plan, new EndWall($"{pod.Id}-fore-wall", pod.Ring(0), pod.Fore - plan.Thickness));
            Cap(draft, plan, new EndWall(pod.RearWall, pod.Rings[^1], pod.Aft));
        }
    }

    private static void Cap(ShipDraft draft, HullPlan plan, EndWall wall)
    {
        var room = wall.Ring.Room;
        var half = room.Outer + plan.Thickness;
        var low = new Vector3(room.Across - half, plan.FloorBottom, wall.From);
        var high = new Vector3(room.Across + half, room.RoofTop + plan.Thickness, wall.From + plan.Thickness);
        draft.Add(Stock.Plate(plan, wall.Id, Box.Around([low, high])));
        foreach (var side in ShipSides.Both)
        {
            draft.Seam(JointKind.Bolt, wall.Ring.Post(side), wall.Id);
        }
    }
}
