using WriteOff.Core.Generation;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Scanning;

public sealed class WreckTests
{
    [Fact]
    public static void Of_Hauler_MassIsTheMassOfItsParts() =>
        Assert.Equal(Hauled.Definition(1).Mass(), Scanned.Wreck(1).Mass);

    [Fact]
    public static void Of_Hauler_SilhouetteIsLongerThanItIsWide()
    {
        var wreck = Scanned.Wreck(1);

        Assert.True(wreck.Length > wreck.Width, $"{wreck.Length} m long and {wreck.Width} m wide");
    }

    [Fact]
    public static void Of_Hauler_SilhouetteIsAtLeastItsStatedLength() =>
        Assert.True(Scanned.Wreck(1).Length >= Hauled.Ship(1).Stats.Length);

    [Fact]
    public static void Of_Hauler_AgeAndPowerAreItsCondition()
    {
        var condition = Hauled.Ship(2).Condition;

        var wreck = Scanned.Wreck(2);

        Assert.Equal((double)condition.Age, wreck.Age);
        Assert.Equal((double)condition.Power, wreck.Power);
    }

    [Theory]
    [MemberData(nameof(Scanned.Seeds), MemberType = typeof(Scanned))]
    public static void Of_Hauler_MaterialSharesAddUpToAHundred(int seed) =>
        Assert.Equal(100, Scanned.Wreck(seed).Materials.Sum(share => share.Percent), 6);

    [Fact]
    public static void Of_Hauler_MaterialSharesLargestFirst()
    {
        var shares = Scanned.Wreck(1).Materials.Select(share => share.Percent).ToList();

        Assert.Equal(shares.OrderDescending(), shares);
    }

    [Theory]
    [MemberData(nameof(Scanned.Seeds), MemberType = typeof(Scanned))]
    public static void Of_Hauler_RoomsCountedFromItsCondition(int seed)
    {
        var rooms = Hauled.Ship(seed).Condition.Rooms;

        var wreck = Scanned.Wreck(seed);

        Assert.Equal(rooms.Count(air => air != RoomAir.Vented), wreck.SealedRooms);
        Assert.Equal(rooms.Count(air => air == RoomAir.Pressurised), wreck.PressurisedRooms);
    }

    [Fact]
    public static void Of_Hauler_OneFuelTankAndOneReactor() =>
        Assert.Equal(["fuel", "reactor"], Scanned.Wreck(1).Hazards);

    [Fact]
    public static void Of_Hauler_MiddleInsideItsSilhouette()
    {
        var wreck = Scanned.Wreck(1);

        Assert.InRange(wreck.Middle.Z, -wreck.Length, wreck.Length);
    }
}
