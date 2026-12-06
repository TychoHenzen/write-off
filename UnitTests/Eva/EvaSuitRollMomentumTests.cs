using System.Numerics;
using WriteOff.Core.Eva;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Eva;

public sealed class EvaSuitRollMomentumTests
{
    private const float Tick = 1f / 60;

    private static readonly EvaSuit RealRollRateSuit = new(Suit.Tunables with { RollRate = 1.5f });

    [Fact]
    [Trait("Example", "E1")]
    public static void Step_NoKeysAfterHoldingRollRightTwoSeconds_KeepsRollingRightAtTheFullRollRate()
    {
        var rolling = Hold(Suit.Drifting(Vector3.Zero), new() { Roll = 1 }, 2);

        var coasted = Hold(rolling, new(), 1);

        var turn = Quaternion.Inverse(rolling.Orientation) * coasted.Orientation;
        AssertVector.Near(new(MathF.Sin(1.5f), MathF.Cos(1.5f), 0), Vector3.Transform(Vector3.UnitY, turn));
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
