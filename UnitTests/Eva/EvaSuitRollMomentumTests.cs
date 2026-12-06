using System.Numerics;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Eva;

public sealed class EvaSuitRollMomentumTests
{
    [Fact]
    [Trait("Example", "E1")]
    public static void Step_NoKeysAfterHoldingRollRightTwoSeconds_KeepsRollingRightAtTheFullRollRate()
    {
        var rolling = RollingSuit.Hold(Suit.Drifting(Vector3.Zero), new() { Roll = 1 }, 2);

        var coasted = RollingSuit.Hold(rolling, new(), 1);

        var turn = Quaternion.Inverse(rolling.Orientation) * coasted.Orientation;
        AssertVector.Near(new(MathF.Sin(1.5f), MathF.Cos(1.5f), 0), Vector3.Transform(Vector3.UnitY, turn));
    }

    [Fact]
    [Trait("Example", "E2")]
    public static void Step_HoldingRollRightFromStill_TurnsLessInTheFirstQuarterSecondThanInTheNext()
    {
        var still = Suit.Drifting(Vector3.Zero);
        var afterFirstQuarter = RollingSuit.Hold(still, new() { Roll = 1 }, 0.25f);
        var afterSecondQuarter = RollingSuit.Hold(afterFirstQuarter, new() { Roll = 1 }, 0.25f);

        var firstQuarter = RollingSuit.RolledRight(still, afterFirstQuarter);
        var secondQuarter = RollingSuit.RolledRight(afterFirstQuarter, afterSecondQuarter);

        // A margin well above float noise, so two equal turns never pass as a build-up.
        Assert.True(firstQuarter + 0.01f < secondQuarter, $"First quarter {firstQuarter}, second {secondQuarter}.");
    }

    [Fact]
    [Trait("Example", "E4")]
    public static void Step_NoKeysAfterBrakingAFullRateRollForOneSecond_StaysStill()
    {
        var rolling = Suit.Drifting(Vector3.Zero) with { RollRate = 1.5f };
        var braked = RollingSuit.Hold(rolling, new() { Brake = true }, 1);

        var coasted = RollingSuit.Hold(braked, new(), 1);

        Assert.Equal(0, RollingSuit.RolledRight(braked, coasted), 3);
    }

    [Fact]
    [Trait("Example", "E4")]
    public static void Step_BrakingAFullRateRollForAQuarterSecond_StillRollsRightButMoreSlowly()
    {
        var rolling = Suit.Drifting(Vector3.Zero) with { RollRate = 1.5f };
        var braked = RollingSuit.Hold(rolling, new() { Brake = true }, 0.25f);

        var turn = RollingSuit.RolledRight(braked, RollingSuit.Step(braked, new() { Brake = true }));

        Assert.InRange(turn, 0.001f, (1.5f * RollingSuit.Tick) - 0.001f);
    }
}
