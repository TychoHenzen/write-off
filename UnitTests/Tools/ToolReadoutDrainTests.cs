using System.Numerics;
using WriteOff.Core.Tools;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Tools;

/// <summary>
/// The tool panel with the drain kit out, on <see cref="Tanks.Ship"/>: a 100 kg keel and plate and the full tank.
/// </summary>
public sealed class ToolReadoutDrainTests
{
    private static readonly Aim OnTheTank = new(Tanks.TankId, new Vector3(0, 0.9f, 0.25f), Vector3.UnitX);

    [Fact]
    public static void Of_DrainKitOnAFullTank_TheTimeTheFluidsHeldAndTheTanksWorth() =>
        Assert.Equal(
            [
                "Drain kit",
                "Drain: 9.4 s",
                "720 kg, ferrous 41.7%, mixed scrap",
                "Holds 400 kg fuel, 20 kg water",
                "Part value 300 credits at 100% condition, scrap value 100 credits",
            ],
            Lines(0));

    [Fact]
    public static void Of_WhileDraining_HowFarAlong() => Assert.Equal("Drain: 50%", Lines(4.7f)[1]);

    private static string[] Lines(float heldSeconds)
    {
        var hand = ToolNumbers.Hand();
        hand.Press(ToolControls.SelectDrainKit);

        hand.Step(Tanks.Ship, OnTheTank, heldSeconds);

        return ToolReadout.Of(hand, ToolNumbers.Panel).Split('\n');
    }
}
