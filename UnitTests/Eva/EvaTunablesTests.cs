using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Eva;

public sealed class EvaTunablesTests
{
    [Fact]
    public static void Problems_PositiveValues_None() => Assert.Empty(Suit.Tunables.Problems());

    [Fact]
    public static void Problems_AllZero_NamesEveryValue()
    {
        var zero = Suit.Tunables with
        {
            ThrustAcceleration = 0,
            TopSpeed = 0,
            BrakeDeceleration = 0,
            RollRate = 0,
            LookSensitivity = 0,
        };

        var names = zero.Problems().Select(problem => problem.Split(' ')[0]);

        Assert.Equal(
            ["thrust_acceleration", "top_speed", "brake_deceleration", "roll_rate", "look_sensitivity"],
            names);
    }
}
