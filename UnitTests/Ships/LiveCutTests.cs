using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Ships;

/// <summary>What a cut would set off, and how the tool panel words it before the cut is made.</summary>
public sealed class LiveCutTests
{
    // In Tanks.Ship, bolt 1 holds the tank, with its 400 kg of fuel and 20 kg of water, to the plate.
    [Fact]
    [Trait("Example", "E13")]
    public static void Of_JointOfAFullTank_HoldsItsFuelAndNoRoom()
    {
        var live = LiveCut.Of(Tanks.Ship, Tanks.Ship.Joint(new JointId(1)));

        Assert.Equal(400, live.FuelMass);
        Assert.Empty(live.Spaces);
        Assert.True(live.IsLive);
    }

    [Fact]
    [Trait("Example", "E13")]
    public static void Warning_JointOfAFullTank_SaysItHoldsFuel() =>
        Assert.Equal("Live: holds 400 kg fuel", LiveCut.Of(Tanks.Ship, Tanks.Ship.Joint(new JointId(1))).Warning);

    [Fact]
    [Trait("Example", "E13")]
    public static void Warning_JointOfAWallOfARoomThatHoldsAir_SaysTheRoomHoldsAir()
    {
        var room = Hauled.Graph(1).Parts.First(part => part.Pressurised.Count > 0 && part.Kind == PartKind.Plate);
        var graph = Hauled.Graph(1);

        Assert.Equal("Live: room holds air", LiveCut.Of(graph, graph.JointsOf(room.Id)[0]).Warning);
    }

    [Fact]
    public static void Warning_JointThatSetsNothingOff_Empty()
    {
        var drained = Draining.Drain(Tanks.Ship, Tanks.TankId).Graph;

        var live = LiveCut.Of(drained, drained.Joint(new JointId(1)));

        Assert.False(live.IsLive);
        Assert.Equal(string.Empty, live.Warning);
    }

    [Fact]
    public static void Warning_JointOfAFuelTankInsideARoomThatHoldsAir_SaysBoth()
    {
        var ship = Tanks.Ship;
        var room = ship.Part(new PartId("plate")).Shape.Bounds();
        var bothHeld = ship.Parts.Select(part => part with { Pressurised = [room] });
        var graph = new StructureGraph(ship.Keel, bothHeld, ship.Joints);

        Assert.Equal("Live: room holds air, holds 400 kg fuel", LiveCut.Of(graph, graph.Joint(new JointId(1))).Warning);
    }
}
