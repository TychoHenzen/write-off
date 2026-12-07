using System.Numerics;
using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

public sealed class ShipValidationTests
{
    [Fact]
    [Trait("Example", "E6")]
    public static void BrokenRules_TwoHalvesNothingJoins_BreaksTheClampRule()
    {
        var halves = ShipFiles.With(
            [
                ShipFiles.Box("aft-keel", new(0, 0, 20), new(1, 1, 10)),
                ShipFiles.Box("aft-plate", new(0, 0.55f, 20), new(2, 0.1f, 2)),
            ],
            [ShipFiles.Joint(JointKind.Weld, ("aft-keel", "aft-plate"), new(0, 0.5f, 20))]);

        Assert.Contains(ShipRule.Clamp, ShipValidation.BrokenRules(halves));
    }

    [Fact]
    [Trait("Example", "E7")]
    public static void BrokenRules_RoomWithoutDoorWalledInFrames_BreaksTheReachRule() =>
        Assert.Contains(ShipRule.Reach, ShipValidation.BrokenRules(ClosedRoom(PartKind.Frame)));

    [Fact]
    [Trait("Example", "E7")]
    public static void BrokenRules_FrameRoomWithADoorway_KeepsTheReachRule() =>
        Assert.DoesNotContain(ShipRule.Reach, ShipValidation.BrokenRules(WithDoorway(ClosedRoom(PartKind.Frame))));

    [Fact]
    [Trait("Example", "E7")]
    public static void BrokenRules_RoomWithoutDoorWalledInComponents_BreaksTheReachRule() =>
        Assert.Contains(ShipRule.Reach, ShipValidation.BrokenRules(ClosedRoom(PartKind.Component)));

    [Fact]
    [Trait("Example", "E8")]
    public static void BrokenRules_WorthOneCreditOverTheBand_BreaksTheValueRule()
    {
        // The keel and the plate are 100 kg of ferrous each, so at 1 credit a kilogram the ship is worth 200.
        var value = new ValueTunables
        {
            Prices = [MaterialPrice.Of(Streams.Ferrous, 1)],
            MinValue = 0,
            MaxValue = 199,
        };

        Assert.Contains(ShipRule.Value, ShipValidation.BrokenRules(ShipFiles.KeelAndPlate, value));
    }

    /// <summary>
    /// <paramref name="room"/>, a <see cref="ClosedRoom"/>, with its fore wall swapped for a doorway: a panel each
    /// side of a 0.8 m wide, 1.2 m high door, and a lintel over it, all of the fore wall's kind and joined to the ship.
    /// </summary>
    private static ShipDefinition WithDoorway(ShipDefinition room)
    {
        var fore = room.Parts.Single(part => part.Id == "room-fore");
        PartDefinition Piece(string id, Vector3 center, Vector3 size) =>
            fore with { Id = id, Center = center, Size = size };

        return room with
        {
            Parts =
            [
                .. room.Parts.Where(part => part != fore),
                Piece("door-port", new(-0.7f, 1.8f, -1.1f), new(0.6f, 2, 0.2f)),
                Piece("door-starboard", new(0.7f, 1.8f, -1.1f), new(0.6f, 2, 0.2f)),
                Piece("door-lintel", new(0, 2.4f, -1.1f), new(0.8f, 0.8f, 0.2f)),
            ],
            Joints =
            [
                .. room.Joints.Where(joint => joint.B != fore.Id),
                ShipFiles.Joint(JointKind.Weld, ("room-floor", "door-port"), new(-0.7f, 0.8f, -1.1f)),
                ShipFiles.Joint(JointKind.Weld, ("room-floor", "door-starboard"), new(0.7f, 0.8f, -1.1f)),
                ShipFiles.Joint(JointKind.Weld, ("room-roof", "door-lintel"), new(0, 2.8f, -1.1f)),
            ],
        };
    }

    /// <summary>
    /// <see cref="ShipFiles.KeelAndPlate"/> with a room standing on the plate: a 2 m cube of space with no door,
    /// shut in by six 0.2 m walls of <paramref name="walls"/>, every wall joined to the ship.
    /// </summary>
    private static ShipDefinition ClosedRoom(PartKind walls)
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
