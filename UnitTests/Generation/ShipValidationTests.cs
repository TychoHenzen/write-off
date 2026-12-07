using WriteOff.Core.Generation;
using WriteOff.Core.Geometry;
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

        Assert.Contains(ShipRule.Clamp, ShipValidation.BrokenRules(halves, Hauled.Tunables));
    }

    [Fact]
    [Trait("Example", "E7")]
    public static void BrokenRules_RoomWithoutDoorWalledInFrames_BreaksTheReachRule() => Assert.Contains(
        ShipRule.Reach, ShipValidation.BrokenRules(SealedRooms.Closed(PartKind.Frame), Hauled.Tunables));

    [Fact]
    [Trait("Example", "E7")]
    public static void BrokenRules_FrameRoomWithADoorway_KeepsTheReachRule()
    {
        var open = SealedRooms.WithDoorway(SealedRooms.Closed(PartKind.Frame), 1);

        Assert.DoesNotContain(ShipRule.Reach, ShipValidation.BrokenRules(open, Hauled.Tunables));
    }

    [Fact]
    [Trait("Example", "E7")]
    public static void SealedSpaces_RoomWalledInFrames_IsTheInsideOfTheRoom()
    {
        var shut = ShipValidation.SealedSpaces(SealedRooms.Closed(PartKind.Frame), Hauled.Tunables.SuitWidth);

        var around = Box.Around(shut.SelectMany(space =>
            new[] { space.Center - (space.Size / 2), space.Center + (space.Size / 2) }));
        AssertVector.Near(new(0, 1.8f, 0), around.Center);
        AssertVector.Near(new(2, 2, 2), around.Size);
    }

    [Fact]
    [Trait("Example", "E7")]
    public static void BrokenRules_RoomWithoutDoorWalledInComponents_BreaksTheReachRule() => Assert.Contains(
        ShipRule.Reach, ShipValidation.BrokenRules(SealedRooms.Closed(PartKind.Component), Hauled.Tunables));

    [Fact]
    [Trait("Example", "E8")]
    public static void BrokenRules_WorthOneCreditOverTheBand_BreaksTheValueRule() =>
        Assert.Contains(ShipRule.Value, RulesBrokenInABandOf(0, 199));

    [Fact]
    [Trait("Example", "E8")]
    public static void BrokenRules_WorthExactlyTheTopOfTheBand_KeepsTheValueRule() =>
        Assert.DoesNotContain(ShipRule.Value, RulesBrokenInABandOf(0, 200));

    [Fact]
    [Trait("Example", "E8")]
    public static void BrokenRules_WorthOneCreditUnderTheBand_BreaksTheValueRule() =>
        Assert.Contains(ShipRule.Value, RulesBrokenInABandOf(201, 1000));

    [Fact]
    [Trait("Example", "E8")]
    public static void BrokenRules_WorthExactlyTheBottomOfTheBand_KeepsTheValueRule() =>
        Assert.DoesNotContain(ShipRule.Value, RulesBrokenInABandOf(200, 1000));

    // The keel and the plate are 100 kg of ferrous each, so at 1 credit a kilogram the ship is worth 200.
    private static IReadOnlyList<ShipRule> RulesBrokenInABandOf(double bottom, double top)
    {
        var value = new ValueTunables
        {
            Prices = [MaterialPrice.Of(Streams.Ferrous, 1)],
            MinValue = bottom,
            MaxValue = top,
        };

        return ShipValidation.BrokenRules(ShipFiles.KeelAndPlate, Hauled.Tunables with { Value = value });
    }
}
