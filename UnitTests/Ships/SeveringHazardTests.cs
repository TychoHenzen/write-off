using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Ships;

/// <summary>
/// What a cut sets off: a part that still holds fuel ignites. <see cref="Tanks.Ship"/>: bolt 1 holds the tank, with
/// its 400 kg of fuel, to the plate.
/// </summary>
public sealed class SeveringHazardTests
{
    // ASSUMPTION: the lance cuts a fuel line or tank by cutting a joint that holds it, so cutting a joint of a part
    // that still holds fuel is cutting it live.
    [Fact]
    [Trait("Example", "E13")]
    public static void Sever_JointOfAPartThatHoldsFuel_Ignites() =>
        Assert.True(Severing.Sever(Tanks.Ship, new JointId(1), 0).Ignited);
}
