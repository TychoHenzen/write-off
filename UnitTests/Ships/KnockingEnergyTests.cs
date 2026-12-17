using WriteOff.Core.Ships;
using Xunit;

namespace WriteOff.UnitTests.Ships;

/// <summary>How much energy a hit carries: half the lighter body's mass times the closing speed squared.</summary>
public sealed class KnockingEnergyTests
{
    [Theory]
    [InlineData(60, 6, 1080)]
    [InlineData(90, 6, 1620)]
    [InlineData(90, 0.5, 11.25)]
    public static void Energy_AgainstABodyThatCannotMove_HalfTheMassTimesTheSpeedSquared(
        double mass, double speed, double joules) =>
        Assert.Equal(joules, Knocking.Energy(mass, double.PositiveInfinity, speed));

    [Fact]
    public static void Energy_TwoBodies_UsesTheLighterMassWhicheverIsFirst()
    {
        var lighterFirst = Knocking.Energy(90, 1000, 6);
        var heavierFirst = Knocking.Energy(1000, 90, 6);

        Assert.Equal(1620, lighterFirst);
        Assert.Equal(1620, heavierFirst);
    }

    [Fact]
    public static void Energy_BodiesAtRest_Nothing() => Assert.Equal(0, Knocking.Energy(90, 1000, 0));
}
