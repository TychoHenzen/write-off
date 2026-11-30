using System.Numerics;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.Core.Tools;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Tools;

/// <summary><see cref="Tanks.Ship"/>: the tank's bolt sits at y 0.6, and draining the tank takes 9.4 s.</summary>
public sealed class ToolHandDrainTests
{
    private const float DrainSeconds = 1 + (420f / 50);

    private static readonly Aim OnTheTankNearItsBolt = new(Tanks.TankId, new Vector3(0, 0.65f, 0), Vector3.UnitX);

    [Fact]
    public static void Step_DrainKitOnTheTankNearItsBolt_DrainsWithoutTakingTheBolt()
    {
        var hand = DrainKit(new TankFarm());

        hand.Step(Tanks.Ship, OnTheTankNearItsBolt, 0);

        Assert.Null(hand.Target);
        Assert.Equal(new DrainJob(Tanks.TankId, DrainSeconds), hand.Job);
    }

    [Fact]
    public static void Step_DrainKitOnAPlate_NoJob()
    {
        var hand = DrainKit(new TankFarm());

        hand.Step(Tanks.Ship, new Aim(new PartId("plate"), new Vector3(0.7f, 0.6f, 0), Vector3.UnitX), 0);

        Assert.Null(hand.Job);
    }

    [Fact]
    public static void Step_HeldLongEnough_PumpsTheFluidsIntoTheTankFarm()
    {
        var tanks = new TankFarm();

        var change = DrainKit(tanks).Step(Tanks.Ship, OnTheTankNearItsBolt, DrainSeconds);

        Assert.Equal(Tanks.Tank.Fluids, tanks.Contents);
        Assert.Empty(Assert.IsType<Drained>(change).Graph.Part(Tanks.TankId).Fluids);
    }

    [Fact]
    public static void Step_HeldPartway_PumpsNothingYet()
    {
        var tanks = new TankFarm();

        var change = DrainKit(tanks).Step(Tanks.Ship, OnTheTankNearItsBolt, DrainSeconds / 2);

        Assert.Null(change);
        Assert.Empty(tanks.Contents);
    }

    [Fact]
    public static void Step_DriverFinishingTheBolt_PumpsNothing()
    {
        var tanks = new TankFarm();

        var change = ToolNumbers.Hand(tanks).Step(Tanks.Ship, OnTheTankNearItsBolt, 2);

        Assert.IsType<Severance>(change);
        Assert.Empty(tanks.Contents);
    }

    private static ToolHand DrainKit(TankFarm tanks)
    {
        var hand = ToolNumbers.Hand(tanks);
        hand.Press(ToolControls.SelectDrainKit);
        return hand;
    }
}
