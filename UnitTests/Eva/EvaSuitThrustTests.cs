using System.Numerics;
using FsCheck;
using FsCheck.Fluent;
using WriteOff.Core.Eva;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Eva;

public sealed class EvaSuitThrustTests
{
    private static readonly Vector3 Forward = -Vector3.UnitZ;
    private static readonly EvaPose Still = Suit.Drifting(Vector3.Zero);

    [Fact]
    public static void Step_ForwardThrustAtRest_AcceleratesAlongMinusZ() =>
        AssertVector.Near(new(0, 0, -2), Suit.Step(Still, new() { Thrust = Forward }, 0.5f).Velocity);

    [Fact]
    public static void Step_DiagonalThrust_AcceleratesNoFasterThanOneAxis()
    {
        var pose = Suit.Step(Still, new() { Thrust = new(1, 1, -1) }, 0.5f);

        Assert.Equal(2, pose.Velocity.Length(), 4);
    }

    [Fact]
    public static void Step_TurnedSuit_ThrustsAlongItsOwnForward()
    {
        var turnedLeft = new EvaPose(Quaternion.CreateFromAxisAngle(Vector3.UnitY, MathF.PI / 2), Vector3.Zero);

        AssertVector.Near(new(-2, 0, 0), Suit.Step(turnedLeft, new() { Thrust = Forward }, 0.5f).Velocity);
    }

    [Fact]
    public static void Step_NoInput_KeepsDrifting() =>
        AssertVector.Near(new(1, 2, 3), Suit.Step(Suit.Drifting(new(1, 2, 3)), new(), 1).Velocity);

    [Fact]
    public static void Step_ThrustPastTopSpeed_StopsAtTopSpeed()
    {
        var pose = Suit.Step(Suit.Drifting(new(0, 0, -5.9f)), new() { Thrust = Forward }, 1);

        AssertVector.Near(new(0, 0, -6), pose.Velocity);
    }

    [Fact]
    public static void Step_ThrustWhileFasterThanTopSpeed_SteersWithoutSlowingOrSpeedingUp()
    {
        var pose = Suit.Step(Suit.Drifting(new(0, 0, -10)), new() { Thrust = Vector3.UnitX }, 0.5f);

        Assert.Equal(10, pose.Velocity.Length(), 4);
        Assert.True(pose.Velocity.X > 0);
    }

    [Theory]
    [InlineData(-10, 0.5f, -7)]
    [InlineData(-1, 1, 0)]
    [InlineData(0, 1, 0)]
    public static void Step_Brake_SlowsWithoutReversing(float speed, float deltaSeconds, float expected) =>
        AssertVector.Near(
            new(0, 0, expected),
            Suit.Step(Suit.Drifting(new(0, 0, speed)), new() { Brake = true }, deltaSeconds).Velocity);

    [Fact]
    public static void Step_BrakeAndThrust_BrakeWins() =>
        AssertVector.Near(Vector3.Zero, Suit.Step(Still, new() { Thrust = Forward, Brake = true }, 1).Velocity);

    [Fact]
    public static void Step_AnyThrustFromBelowTopSpeed_NeverExceedsTopSpeed() =>
        Prop.ForAll<sbyte, sbyte, sbyte>((x, y, z) =>
            {
                var thrust = new Vector3(x, y, z) / 128f;
                var pose = Suit.Drifting(new Vector3(z, x, y) / 64f);
                var speed = Suit.Step(pose, new() { Thrust = thrust }, 1).Velocity.Length();
                return speed <= Suit.Tunables.TopSpeed + 1e-4f;
            })
            .QuickCheckThrowOnFailure();
}
