using System.Numerics;
using WriteOff.Core.Eva;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Eva;

public sealed class EvaSuitRollMomentumTests
{
    private const float Tick = 1f / 60;

    // The issue's roll: 1.5 rad/s at full rate, reached in 1.5 s of holding a roll key and stopped in 1 s of brake.
    private static readonly EvaSuit RealRollRateSuit =
        new(Suit.Tunables with { RollRate = 1.5f, RollAcceleration = 1, RollBrakeDeceleration = 1.5f });

    [Fact]
    [Trait("Example", "E1")]
    public static void Step_NoKeysAfterHoldingRollRightTwoSeconds_KeepsRollingRightAtTheFullRollRate()
    {
        var rolling = Hold(Suit.Drifting(Vector3.Zero), new() { Roll = 1 }, 2);

        var coasted = Hold(rolling, new(), 1);

        var turn = Quaternion.Inverse(rolling.Orientation) * coasted.Orientation;
        AssertVector.Near(new(MathF.Sin(1.5f), MathF.Cos(1.5f), 0), Vector3.Transform(Vector3.UnitY, turn));
    }

    [Fact]
    [Trait("Example", "E2")]
    public static void Step_HoldingRollRightFromStill_TurnsLessInTheFirstQuarterSecondThanInTheNext()
    {
        var still = Suit.Drifting(Vector3.Zero);
        var afterFirstQuarter = Hold(still, new() { Roll = 1 }, 0.25f);
        var afterSecondQuarter = Hold(afterFirstQuarter, new() { Roll = 1 }, 0.25f);

        var firstQuarter = RolledRight(still, afterFirstQuarter);
        var secondQuarter = RolledRight(afterFirstQuarter, afterSecondQuarter);

        // A margin well above float noise, so two equal turns never pass as a build-up.
        Assert.True(firstQuarter + 0.01f < secondQuarter, $"First quarter {firstQuarter}, second {secondQuarter}.");
    }

    [Fact]
    [Trait("Example", "E4")]
    public static void Step_NoKeysAfterBrakingAFullRateRollForOneSecond_StaysStill()
    {
        var rolling = Suit.Drifting(Vector3.Zero) with { RollRate = 1.5f };
        var braked = Hold(rolling, new() { Brake = true }, 1);

        var coasted = Hold(braked, new(), 1);

        Assert.Equal(0, RolledRight(braked, coasted), 3);
    }

    [Fact]
    [Trait("Example", "E4")]
    public static void Step_BrakingAFullRateRollForAQuarterSecond_StillRollsRightButMoreSlowly()
    {
        var rolling = Suit.Drifting(Vector3.Zero) with { RollRate = 1.5f };
        var braked = Hold(rolling, new() { Brake = true }, 0.25f);

        var turn = RolledRight(braked, RealRollRateSuit.Step(braked, new() { Brake = true }, Tick));

        Assert.InRange(turn, 0.001f, (1.5f * Tick) - 0.001f);
    }

    private static float RolledRight(EvaPose from, EvaPose to)
    {
        var up = Vector3.Transform(Vector3.UnitY, Quaternion.Inverse(from.Orientation) * to.Orientation);
        return MathF.Atan2(up.X, up.Y);
    }

    private static EvaPose Hold(EvaPose pose, EvaInput input, float seconds)
    {
        for (var tick = 0; tick < MathF.Round(seconds / Tick); tick++)
        {
            pose = RealRollRateSuit.Step(pose, input, Tick);
        }

        return pose;
    }
}
