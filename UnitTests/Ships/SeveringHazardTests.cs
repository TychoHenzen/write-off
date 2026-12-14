using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Ships;

/// <summary>
/// What a cut sets off: cutting a joint of a part that still holds fuel ignites it, and cutting a joint of a wall of a
/// room that still holds air blows the room out.
/// </summary>
public sealed class SeveringHazardTests
{
    // A room 2 m on a side standing on KeelAndPlate's plate, from y 0.55 up.
    private static readonly Box Room = new(new(0, 1.5f, 0), new(2, 1.9f, 2));

    // ASSUMPTION: the lance cuts a fuel line or tank by cutting a joint that holds it, so cutting a joint of a part
    // that still holds fuel is cutting it live.
    // In Tanks.Ship, bolt 1 holds the tank, with its 400 kg of fuel, to the plate.
    [Fact]
    [Trait("Example", "E13")]
    public static void Sever_JointOfAPartThatHoldsFuel_Ignites() =>
        Assert.True(Severing.Sever(Tanks.Ship, new JointId(1), 0).Ignited);

    // ASSUMPTION: cutting a joint of a part that borders a room is cutting into that room, as with a fuel line.
    [Fact]
    [Trait("Example", "E13")]
    public static void Sever_JointOfAWallOfARoomThatStillHoldsAir_BlowsOut()
    {
        var sealedRoom = ShipFiles.Assemble(Sealed(ShipFiles.KeelAndPlate));

        Assert.True(Severing.Sever(sealedRoom, new JointId(0), 0).BlewOut);
    }

    // ASSUMPTION: a wall of a room is a part that borders the room's space, as Part.Indoors lists it.
    [Fact]
    [Trait("Example", "E13")]
    public static void Sever_GeneratedHauler_ItsFuelLineIgnitesAndAWallOfARoomThatHoldsAirBlowsOut()
    {
        var graph = Hauled.Graph(1);
        var fuelLine = graph.Parts.First(part => part.Id.Value.StartsWith("fuel-pipe-", StringComparison.Ordinal));
        var room = Hauled.Definition(1).Pressurised[0];
        var wall = graph.Parts.First(part => part.Indoors.Contains(room));

        var lineCut = Severing.Sever(graph, graph.JointsOf(fuelLine.Id)[0].Id, 0);
        var wallCut = Severing.Sever(graph, graph.JointsOf(wall.Id)[0].Id, 0);

        Assert.True(lineCut.Ignited);
        Assert.True(wallCut.BlewOut);
    }

    [Fact]
    [Trait("Example", "E14")]
    public static void Sever_SecondJointOfAWallOfARoomThatBlewOut_DoesNotBlowOutAgain()
    {
        // KeelAndPlate with a second weld, so the plate under a room that holds air is held by joints 0 and 1.
        var secondWeld = ShipFiles.Joint(JointKind.Weld, ("keel", "plate"), new(0.5f, 0.5f, 0));
        var ship = Sealed(ShipFiles.With([], [secondWeld]));
        var firstCut = Severing.Sever(ShipFiles.Assemble(ship), new JointId(0), 0);

        var secondCut = Severing.Sever(firstCut.Graph, new JointId(1), 0);

        Assert.False(secondCut.BlewOut);
    }

    [Fact]
    [Trait("Example", "E14")]
    public static void Shove_PlayerOutsideNearACutThatBlewOut_PushesThemAwayFromTheRoomAtTheBlastSpeed()
    {
        // KeelAndPlate's weld, at (0, 0.5, 0), holds the plate under a room that holds air. The player floats 1.5 m
        // from the weld, beside the room, so within the 3 m of the cut that #146 says the blast reaches.
        var cut = Severing.Sever(ShipFiles.Assemble(Sealed(ShipFiles.KeelAndPlate)), new JointId(0), 0);
        var hazards = DataFile.Load<HazardTunables>("hazards.json");
        var player = new Vector3(1.5f, 0.5f, 0);

        var shove = Blowout.Shove(cut, player, hazards);

        Assert.Equal(hazards.BlastSpeed, shove.Length(), 0.001f);
        Assert.True(Vector3.Dot(shove, player - Room.Center) > 0, $"the shove {shove} points back into the room");
        Assert.True(Vector3.Dot(shove, player - new Vector3(0, 0.5f, 0)) > 0, $"the shove {shove} points at the cut");
    }

    [Fact]
    [Trait("Example", "E14")]
    public static void Shove_LooseCrateInsideARoomThatBlewOut_ThrowsItOutThroughTheCutAtTheBlastSpeed()
    {
        // A loose crate at the middle of the room, 1 m above the plate that KeelAndPlate's weld, at (0, 0.5, 0), holds.
        var cut = Severing.Sever(ShipFiles.Assemble(Sealed(ShipFiles.KeelAndPlate)), new JointId(0), 0);
        var hazards = DataFile.Load<HazardTunables>("hazards.json");
        var crate = Room.Center;

        var shove = Blowout.Shove(cut, crate, hazards);

        Assert.Equal(hazards.BlastSpeed, shove.Length(), 0.001f);
        Assert.True(Vector3.Dot(shove, new Vector3(0, 0.5f, 0) - crate) > 0, $"the shove {shove} points off the cut");
    }

    // The ship with Room inside it, still holding its air.
    private static ShipDefinition Sealed(ShipDefinition ship) => ship with { Indoors = [Room], Pressurised = [Room] };
}
