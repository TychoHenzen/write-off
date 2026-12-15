using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Ships;

public sealed class DrainingTests
{
    [Fact]
    public static void Drain_FullTank_ReturnsItsFluids() =>
        Assert.Equal(Tanks.Tank.Fluids, Draining.Drain(Tanks.Ship, Tanks.TankId).Fluids);

    [Fact]
    public static void Drain_FullTank_LeavesItEmptyAndLighter()
    {
        var tank = Draining.Drain(Tanks.Ship, Tanks.TankId).Graph.Part(Tanks.TankId);

        Assert.Empty(tank.Fluids);
        Assert.Equal(100, tank.Mass);
    }

    [Fact]
    public static void Drain_FullTank_KeepsEveryJointAndSplitsNothing()
    {
        var drained = Draining.Drain(Tanks.Ship, Tanks.TankId);

        Assert.Equal(Tanks.Ship.Joints, drained.Graph.Joints);
        Assert.Null(drained.Split);
        Assert.Equal(Tanks.TankId, drained.Part);
    }

    [Fact]
    public static void Drain_UnknownPart_Throws() =>
        Assert.Throws<KeyNotFoundException>(() => Draining.Drain(Tanks.Ship, new PartId("nose")));

    // ASSUMPTION: the player drains a fuel line by working the drain kit once on one of its pipes, and may then cut any
    // joint of that pipe, also the bolts to the next pipes of the line.
    [Fact]
    [Trait("Example", "E15")]
    public static void Drain_FuelLineOfAGeneratedHauler_LeavesItSafeToCut()
    {
        var hauler = Hauled.Graph(1);
        var pipe = hauler.Parts.First(part => part.Id.Value.StartsWith("fuel-pipe-", StringComparison.Ordinal)).Id;

        var drained = Draining.Drain(hauler, pipe).Graph;

        var cuts = drained.JointsOf(pipe).Select(joint => Severing.Sever(drained, joint.Id, 0));
        Assert.DoesNotContain(cuts, cut => cut.Ignited || cut.BlewOut);
    }
}
