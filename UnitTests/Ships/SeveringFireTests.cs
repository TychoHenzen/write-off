using WriteOff.Core.Materials;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Ships;

/// <summary>What the fire of a live cut does to the part that held the fuel.</summary>
public sealed class SeveringFireTests
{
    // ASSUMPTION: the fire burns fuel only, so the 20 kg of water that Tanks.Tank also holds stays in it.
    [Fact]
    [Trait("Example", "E15")]
    public static void Sever_JointOfATankThatHoldsFuel_BurnsUpAllItsFuel()
    {
        // Bolt 1 is the only joint that holds the tank, with its 400 kg of fuel, to the ship.
        var cut = Severing.Sever(Tanks.Ship, new JointId(1), 0);

        Assert.Equal([FluidMass.Of(Tanks.Water, 20)], cut.Graph.Part(Tanks.TankId).Fluids);
    }

    [Fact]
    [Trait("Example", "E15")]
    public static void Sever_JointOfATankThatHoldsFuel_NamesTheTankAsTheBurningPart()
    {
        var cut = Severing.Sever(Tanks.Ship, new JointId(1), 0);

        Assert.Equal([Tanks.TankId], cut.Burned);
    }

    [Fact]
    [Trait("Example", "E15")]
    public static void Sever_JointOfADrainedTank_BurnsNothing()
    {
        var drained = Draining.Drain(Tanks.Ship, Tanks.TankId).Graph;

        Assert.Empty(Severing.Sever(drained, new JointId(1), 0).Burned);
    }

    // The shipped generator's tank holds 400 kg of fuel and no other fluid, so the fire leaves it empty.
    [Fact]
    [Trait("Example", "E15")]
    public static void Sever_JointOfAGeneratedHaulersFuelTank_LeavesItEmpty()
    {
        var hauler = Hauled.Graph(1);
        var tank = hauler.Parts.First(part => part.Look == "fuel-tank");

        var burnt = Severing.Sever(hauler, hauler.JointsOf(tank.Id)[0].Id, 0);

        Assert.Empty(burnt.Graph.Part(tank.Id).Fluids);
    }

    [Fact]
    [Trait("Example", "E15")]
    public static void Sever_JointOfAGeneratedHaulersFuelLine_BurnsUpItsFuel()
    {
        var hauler = Hauled.Graph(1);
        var line = hauler.Parts.First(part => part.Id.Value.StartsWith("fuel-pipe-", StringComparison.Ordinal));

        var burnt = Severing.Sever(hauler, hauler.JointsOf(line.Id)[0].Id, 0);

        Assert.DoesNotContain(burnt.Graph.Part(line.Id).Fluids, entry => entry.Fluid == Tanks.Fuel);
    }
}
