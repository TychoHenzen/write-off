using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

public sealed class ShipValidationTests
{
    [Fact]
    [Trait("Example", "E6")]
    public static void BrokenRules_TwoHalvesNothingJoins_BreaksTheClampRule()
    {
        var halves = ShipFiles.With(
            [
                ShipFiles.Box("aft-keel", new(0, 0, 20), new(1, 1, 10)),
                ShipFiles.Box("aft-plate", new(0, 0.55f, 20), new(2, 0.1f, 2)),
            ],
            [ShipFiles.Joint(JointKind.Weld, ("aft-keel", "aft-plate"), new(0, 0.5f, 20))]);

        Assert.Contains(ShipRule.Clamp, ShipValidation.BrokenRules(halves));
    }
}
