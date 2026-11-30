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
}
