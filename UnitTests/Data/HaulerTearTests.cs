using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Data;

/// <summary>
/// What the player reads once the grapple has torn a part of the hand-built hauler loose, by the shipped data files.
/// </summary>
public sealed class HaulerTearTests
{
    [Fact]
    [Trait("Example", "E11")]
    public static void Pull_ConsoleOnItsLastBolt_TearsItLooseAtSixtyPercent()
    {
        var driven = Pulls.Driven(Shipped.Hauler(), "console", 1);

        var freed = Pulls.On(driven, "console", 1);

        Assert.Empty(freed.JointsOf(new PartId("console")));
        Assert.Equal(
            "Part value 465 credits at 60% condition, scrap value 258 credits",
            Shipped.Panel(freed, "console")[^1]);
    }

    [Fact]
    [Trait("Example", "E11")]
    public static void Pull_ConsoleOnItsLastBoltBeforeASecond_StillHoldsIt()
    {
        var driven = Pulls.Driven(Shipped.Hauler(), "console", 1);

        var held = Pulls.On(driven, "console", 0.75f);

        Assert.Single(held.JointsOf(new PartId("console")));
        Assert.Equal(0.8, held.Part(new PartId("console")).Condition);
    }

    [Fact]
    [Trait("Example", "E12")]
    public static void Pull_PumpOnTwoBolts_TearsBothOutInTwoSecondsAtFortyPercent()
    {
        var pump = new PartId("pump");

        Assert.Equal(
            "Part value 372 credits at 80% condition, scrap value 155 credits",
            Shipped.Panel(Shipped.Hauler(), "pump")[^1]);
        var freed = Pulls.On(Shipped.Hauler(), "pump", 2);

        Assert.Empty(freed.JointsOf(pump));
        Assert.Equal(
            "Part value 178 credits at 40% condition, scrap value 148 credits",
            Shipped.Panel(freed, "pump")[^1]);
    }

    [Fact]
    [Trait("Example", "E12")]
    public static void Pull_PumpForOneSecond_TearsOneBoltOutAndCostsTwentyPoints()
    {
        var held = Pulls.On(Shipped.Hauler(), "pump", 1);

        Assert.Single(held.JointsOf(new PartId("pump")));
        Assert.Equal(0.6, held.Part(new PartId("pump")).Condition, 6);
    }
}
