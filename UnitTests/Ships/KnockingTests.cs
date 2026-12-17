using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Ships;

/// <summary>What a hit costs the parts in it: its energy, the points it takes off, and where they stop.</summary>
public sealed class KnockingTests
{
    private static readonly PartId Plate = new("plate");
    private static readonly PartId Cube = new("cube");

    [Theory]
    [InlineData(60, double.PositiveInfinity, 6, 1080)]
    [InlineData(90, 1000, 6, 1620)]
    [InlineData(1000, 90, 6, 1620)]
    [InlineData(90, double.PositiveInfinity, 0.5, 11.25)]
    public static void Energy_TwoBodies_HalfTheLighterMassTimesTheSpeedSquared(
        double massOne, double massOther, double speed, double joules) =>
        Assert.Equal(joules, Knocking.Energy(massOne, massOther, speed));

    [Theory]
    [InlineData(100, 0.99)]
    [InlineData(199.9, 0.99)]
    [InlineData(1080, 0.9)]
    [InlineData(1620, 0.84)]
    public static void Hit_Energy_TakesOnePointPer100JoulesRoundedDown(double joules, double kept)
    {
        var knocked = Knocking.Hit(Ship(), [Worn.Hit(joules, "cube")], Worn.Knocks);

        Assert.Equal(kept, knocked!.Graph.Part(Cube).Condition, 12);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(11.25)]
    [InlineData(99.9)]
    public static void Hit_UnderOnePoint_CostsNothing(double joules) =>
        Assert.Null(Knocking.Hit(Ship(), [Worn.Hit(joules, "cube", "plate")], Worn.Knocks));

    [Fact]
    public static void Hit_PartsInTheBlow_EachTakesTheLoss()
    {
        var knocked = Knocking.Hit(Ship(), [Worn.Hit(300, "cube", "plate")], Worn.Knocks);

        Assert.Equal(0.97, knocked!.Graph.Part(Cube).Condition, 12);
        Assert.Equal(0.97, knocked.Graph.Part(Plate).Condition, 12);
        Assert.Equal([Cube, Plate], knocked.Parts);
    }

    [Fact]
    public static void Hit_PartNamedTwiceInOneBlow_LosesOnce()
    {
        var knocked = Knocking.Hit(Ship(), [Worn.Hit(300, "cube", "cube")], Worn.Knocks);

        Assert.Equal(0.97, knocked!.Graph.Part(Cube).Condition, 12);
    }

    [Fact]
    public static void Hit_TwoBlows_AddTheirPointsEachRoundedOnItsOwn()
    {
        var blows = new[] { Worn.Hit(150, "cube"), Worn.Hit(150, "cube", "plate") };

        var knocked = Knocking.Hit(Ship(), blows, Worn.Knocks);

        Assert.Equal(0.98, knocked!.Graph.Part(Cube).Condition, 12);
        Assert.Equal(0.99, knocked.Graph.Part(Plate).Condition, 12);
    }

    [Fact]
    public static void Hit_MorePointsThanTheConditionHas_StopsAtZero()
    {
        var knocked = Knocking.Hit(Worn.At(Ship(), "cube", 0.05), [Worn.Hit(100_000, "cube")], Worn.Knocks);

        Assert.Equal(0, knocked!.Graph.Part(Cube).Condition);
    }

    [Fact]
    public static void Hit_PartAtZero_StaysAtZero()
    {
        var knocked = Knocking.Hit(Worn.At(Ship(), "cube", 0), [Worn.Hit(500, "cube")], Worn.Knocks);

        Assert.Equal(0, knocked!.Graph.Part(Cube).Condition);
    }

    [Fact]
    public static void Hit_Knock_LeavesTheGivenShipAndTheOtherPartsAsTheyWere()
    {
        var ship = Ship();

        var knocked = Knocking.Hit(ship, [Worn.Hit(500, "cube")], Worn.Knocks);

        Assert.Equal(1, ship.Part(Cube).Condition);
        Assert.Equal(ship.Part(Plate), knocked!.Graph.Part(Plate));
        Assert.Equal(ship.Joints, knocked.Graph.Joints);
    }

    [Fact]
    public static void Hit_UnknownPart_Throws() =>
        Assert.Throws<KeyNotFoundException>(() => Knocking.Hit(Ship(), [Worn.Hit(500, "ghost")], Worn.Knocks));

    // A small cube bolted to the plate, which rests on the keel, all new.
    private static StructureGraph Ship() => ShipFiles.Assemble(
        ShipFiles.With(
            [ShipFiles.Box("cube", new(0, 0.75f, 0), new(0.2f, 0.3f, 0.2f))],
            [ShipFiles.Joint(JointKind.Bolt, ("plate", "cube"), new(0, 0.6f, 0))]));
}
