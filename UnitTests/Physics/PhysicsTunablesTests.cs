using WriteOff.Core.Physics;
using Xunit;

namespace WriteOff.UnitTests.Physics;

public sealed class PhysicsTunablesTests
{
    [Fact]
    public static void Problems_PositiveCap_None() =>
        Assert.Empty(new PhysicsTunables { ActiveBodyCap = 1 }.Problems());

    [Theory]
    [InlineData(0)]
    [InlineData(-4)]
    public static void Problems_CapNotAboveZero_NamesTheCap(int cap) =>
        Assert.Equal(
            [$"active_body_cap must be above 0, was {cap}"],
            new PhysicsTunables { ActiveBodyCap = cap }.Problems());
}
