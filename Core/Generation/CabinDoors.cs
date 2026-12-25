using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>
/// Hangs a door in the aisle face of each cabin of a liner, so that a row of cabins reads as a row of doors from the
/// aisle between them. The door is bolted to the cabin it closes.
/// </summary>
internal static class CabinDoors
{
    /// <summary>The look of a cabin, the thing a door is hung on.</summary>
    public const string CabinLook = "cabin";

    /// <summary>The look of the door of a cabin.</summary>
    public const string DoorLook = "cabin-door";

    /// <summary>The id of the door of the cabin <paramref name="cabin"/>.</summary>
    public static string DoorId(string cabin) => $"{cabin}-door";

    public static void Add(ShipDraft draft, HullPlan plan, Standing thing)
    {
        var (cabin, box) = thing;
        var door = plan.Tunables.Outfit.CabinDoor;
        var toAisle = MathF.Sign(cabin.Room.Across - box.Center.X);
        var x = box.Center.X + (toAisle * ((box.Size.X + door.Size.X) / 2));
        var y = box.Center.Y - (box.Size.Y / 2) + (door.Size.Y / 2);
        var place = new Box(new Vector3(x, y, box.Center.Z), door.Size);
        draft.Add(Stock.Part(PartKind.Component, DoorId(cabin.Id), place) with
        {
            Materials = door.Materials,
            Look = DoorLook,
        });
        draft.Seam(JointKind.Bolt, cabin.Id, DoorId(cabin.Id));
    }
}
