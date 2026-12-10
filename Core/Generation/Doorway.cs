using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>Builds a wall between two rooms: a panel each side of the doorway, and a lintel over it.</summary>
internal static class Doorway
{
    public static void Add(ShipDraft draft, DoorWall wall)
    {
        foreach (var side in ShipSides.Both)
        {
            Panel(draft, wall, side);
        }

        Lintel(draft, wall);
    }

    /// <summary>The ids of the plates of <paramref name="wall"/>: its two panels and its lintel.</summary>
    public static IEnumerable<string> Ids(DoorWall wall) =>
        ShipSides.Both.Select(side => wall.Id(ShipSides.Name(side))).Append(wall.Id("lintel"));

    private static void Panel(ShipDraft draft, DoorWall wall, int side)
    {
        var id = wall.Id(ShipSides.Name(side));
        var door = wall.Plan.Tunables.Door.Width / 2;
        var low = new Vector3(side * door, wall.Plan.FloorBottom, wall.Front.Aft);
        var high = new Vector3(side * wall.Half, wall.Top, wall.Rear.Fore);
        draft.Add(Stock.Plate(wall.Plan, id, Box.Around([low, high])));
        draft.Seam(JointKind.Bolt, wall.Front.Rings[^1].Post(side), id);
        draft.Seam(JointKind.Bolt, wall.Rear.Ring(0).Post(side), id);
    }

    private static void Lintel(ShipDraft draft, DoorWall wall)
    {
        var id = wall.Id("lintel");
        var door = wall.Plan.Tunables.Door;
        var low = new Vector3(-door.Width / 2, wall.Plan.DeckLevel + door.Height, wall.Front.Aft);
        var high = new Vector3(door.Width / 2, wall.Top, wall.Rear.Fore);
        draft.Add(Stock.Plate(wall.Plan, id, Box.Around([low, high])));
        foreach (var side in ShipSides.Both)
        {
            draft.Seam(JointKind.Bolt, wall.Id(ShipSides.Name(side)), id);
        }
    }
}
