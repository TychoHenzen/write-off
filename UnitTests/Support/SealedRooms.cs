using System.Numerics;
using WriteOff.Core.Ships;

namespace WriteOff.UnitTests.Support;

/// <summary>Test ships with a room standing on them, for the rule that every room can be reached.</summary>
internal static class SealedRooms
{
    /// <summary>
    /// <paramref name="room"/>, a <see cref="Closed"/>, with its fore wall swapped for a doorway: a panel each
    /// side of a door <paramref name="width"/> metres wide and 1.2 m high, and a lintel over it, all of the fore
    /// wall's kind and joined to the ship.
    /// </summary>
    public static ShipDefinition WithDoorway(ShipDefinition room, float width)
    {
        var fore = room.Parts.Single(part => part.Id == "room-fore");
        var panel = new Vector3(1 - (width / 2), 2, 0.2f);
        var aside = 1 - (panel.X / 2);
        PartDefinition Piece(string id, Vector3 center, Vector3 size) =>
            fore with { Id = id, Center = center, Size = size };

        return room with
        {
            Parts =
            [
                .. room.Parts.Where(part => part != fore),
                Piece("door-port", new(-aside, 1.8f, -1.1f), panel),
                Piece("door-starboard", new(aside, 1.8f, -1.1f), panel),
                Piece("door-lintel", new(0, 2.4f, -1.1f), new(width, 0.8f, 0.2f)),
            ],
            Joints =
            [
                .. room.Joints.Where(joint => joint.B != fore.Id),
                ShipFiles.Joint(JointKind.Weld, ("room-floor", "door-port"), new(-aside, 0.8f, -1.1f)),
                ShipFiles.Joint(JointKind.Weld, ("room-floor", "door-starboard"), new(aside, 0.8f, -1.1f)),
                ShipFiles.Joint(JointKind.Weld, ("room-roof", "door-lintel"), new(0, 2.8f, -1.1f)),
            ],
        };
    }

    /// <summary>
    /// <see cref="ShipFiles.KeelAndPlate"/> with a room standing on the plate: a 2 m cube of space with no door,
    /// shut in by six 0.2 m walls of <paramref name="walls"/>, every wall joined to the ship.
    /// </summary>
    public static ShipDefinition Closed(PartKind walls)
    {
        PartDefinition Wall(string id, Vector3 center, Vector3 size) =>
            ShipFiles.Box(id, center, size) with { Kind = walls };

        return ShipFiles.With(
            [
                Wall("room-floor", new(0, 0.7f, 0), new(2.4f, 0.2f, 2.4f)),
                Wall("room-roof", new(0, 2.9f, 0), new(2.4f, 0.2f, 2.4f)),
                Wall("room-port", new(-1.1f, 1.8f, 0), new(0.2f, 2, 2.4f)),
                Wall("room-starboard", new(1.1f, 1.8f, 0), new(0.2f, 2, 2.4f)),
                Wall("room-fore", new(0, 1.8f, -1.1f), new(2, 2, 0.2f)),
                Wall("room-aft", new(0, 1.8f, 1.1f), new(2, 2, 0.2f)),
            ],
            [
                ShipFiles.Joint(JointKind.Weld, ("plate", "room-floor"), new(0, 0.6f, 0)),
                ShipFiles.Joint(JointKind.Weld, ("room-floor", "room-port"), new(-1.1f, 0.8f, 0)),
                ShipFiles.Joint(JointKind.Weld, ("room-floor", "room-starboard"), new(1.1f, 0.8f, 0)),
                ShipFiles.Joint(JointKind.Weld, ("room-floor", "room-fore"), new(0, 0.8f, -1.1f)),
                ShipFiles.Joint(JointKind.Weld, ("room-floor", "room-aft"), new(0, 0.8f, 1.1f)),
                ShipFiles.Joint(JointKind.Weld, ("room-port", "room-roof"), new(-1.1f, 2.8f, 0)),
            ]);
    }
}
