using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>Which openings the reach rule takes as a way into a room.</summary>
public sealed class ShipValidationOpeningTests
{
    [Theory]
    [Trait("Example", "E7")]
    [InlineData(0.1f)]
    [InlineData(0.8f)]
    [InlineData(0.9f)]
    public static void BrokenRules_DoorwayNoWiderThanTheSuit_BreaksTheReachRule(float width)
    {
        var room = SealedRooms.WithDoorway(SealedRooms.Closed(PartKind.Frame), width);

        Assert.Contains(ShipRule.Reach, ShipValidation.BrokenRules(room, Hauled.Tunables));
    }

    [Fact]
    [Trait("Example", "E7")]
    public static void BrokenRules_RoomWithoutDoorWalledInPlates_KeepsTheReachRule() => Assert.DoesNotContain(
        ShipRule.Reach, ShipValidation.BrokenRules(SealedRooms.Closed(PartKind.Plate), Hauled.Tunables));
}
