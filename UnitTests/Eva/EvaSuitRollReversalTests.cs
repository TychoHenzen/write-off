using System.Numerics;
using WriteOff.Core.Eva;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Eva;

/// <summary>Holding the roll key of the other way during a full-rate roll right: slow, stop, then roll left.</summary>
public sealed class EvaSuitRollReversalTests
{
    private static readonly EvaPose FullRateRight = Suit.Drifting(Vector3.Zero) with { RollRate = 1.5f };
    private static readonly EvaInput RollLeft = new() { Roll = -1 };

    [Fact]
    public static void Step_HoldingRollLeftHalfASecondDuringAFullRateRollRight_StillRollsRightButMoreSlowly()
    {
        var slowed = RollingSuit.Hold(FullRateRight, RollLeft, 0.5f);

        var turn = NextTurn(slowed);

        Assert.InRange(turn, 0.001f, (1.5f * RollingSuit.Tick) - 0.001f);
    }

    [Fact]
    public static void Step_HoldingRollLeftOneAndAHalfSecondsDuringAFullRateRollRight_RollsNoFurther()
    {
        var stopped = RollingSuit.Hold(FullRateRight, RollLeft, 1.5f);

        var turn = NextTurn(stopped);

        Assert.InRange(turn, -0.001f, 0.001f);
    }

    [Fact]
    public static void Step_HoldingRollLeftTwoSecondsDuringAFullRateRollRight_RollsLeft()
    {
        var reversed = RollingSuit.Hold(FullRateRight, RollLeft, 2);

        var turn = NextTurn(reversed);

        Assert.InRange(turn, -1.5f * RollingSuit.Tick, -0.001f);
    }

    private static float NextTurn(EvaPose pose) => RollingSuit.RolledRight(pose, RollingSuit.Step(pose, RollLeft));
}
