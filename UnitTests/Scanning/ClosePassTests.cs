using WriteOff.Core.Scanning;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Scanning;

public sealed class ClosePassTests
{
    [Theory]
    [MemberData(nameof(Scanned.Seeds), MemberType = typeof(Scanned))]
    [Trait("Example", "E7")]
    public static void Of_Hauler_EveryMaterialRangeHoldsItsShare(int seed)
    {
        var wreck = Scanned.Wreck(seed);

        var pass = ClosePass.Of(wreck, Scanned.Scanner);

        Assert.All(wreck.Materials, share => Assert.InRange(
            share.Percent,
            pass.Materials.Single(reading => reading.Material == share.Material).Percent.Low,
            pass.Materials.Single(reading => reading.Material == share.Material).Percent.High));
    }

    [Theory]
    [MemberData(nameof(Scanned.Seeds), MemberType = typeof(Scanned))]
    [Trait("Example", "E7")]
    public static void Of_Hauler_RoomRangesHoldTheSealedAndPressurisedRooms(int seed)
    {
        var wreck = Scanned.Wreck(seed);

        var pass = ClosePass.Of(wreck, Scanned.Scanner);

        Assert.InRange(wreck.SealedRooms, pass.SealedRooms.Low, pass.SealedRooms.High);
        Assert.InRange(wreck.PressurisedRooms, pass.PressurisedRooms.Low, pass.PressurisedRooms.High);
    }

    [Theory]
    [MemberData(nameof(Scanned.Seeds), MemberType = typeof(Scanned))]
    [Trait("Example", "E7")]
    public static void Of_Hauler_HazardRangeHoldsTheHazards(int seed)
    {
        var wreck = Scanned.Wreck(seed);

        var hazards = ClosePass.Of(wreck, Scanned.Scanner).Hazards;

        Assert.InRange(wreck.Hazards.Count, hazards.Low, hazards.High);
    }

    [Fact]
    public static void Of_Hauler_NamesTheFuelAndTheReactor() =>
        Assert.Equal(["fuel", "reactor"], ClosePass.Of(Scanned.Wreck(1), Scanned.Scanner).HazardKinds);

    [Fact]
    [Trait("Example", "E7")]
    public static void Lines_Hauler_EveryReadingSaysGiveOrTake()
    {
        var lines = ClosePass.Of(Scanned.Wreck(1), Scanned.Scanner).Lines;

        Assert.Equal("material mix:", lines[0]);
        Assert.All(lines.Skip(1), line => Assert.Contains(", give or take ", line, StringComparison.Ordinal));
    }

    [Fact]
    [Trait("Example", "E7")]
    public static void Lines_Hauler_NamesRoomsAndHazardsLast()
    {
        var lines = ClosePass.Of(Scanned.Wreck(1), Scanned.Scanner).Lines;

        Assert.Matches("^sealed rooms [0-9]+, give or take [0-9]+$", lines[^3]);
        Assert.Matches("^pressurised rooms [0-9]+, give or take [0-9]+$", lines[^2]);
        Assert.Matches("^hazards [0-9]+, give or take [0-9]+: fuel, reactor$", lines[^1]);
    }

    [Fact]
    public static void Lines_Hauler_LargestMaterialReadingFirst()
    {
        var pass = ClosePass.Of(Scanned.Wreck(1), Scanned.Scanner);

        var largest = pass.Materials.MaxBy(reading => reading.Percent.Reading);

        Assert.StartsWith($"  {largest.Material.Name} ", pass.Lines[1], StringComparison.Ordinal);
    }

    [Fact]
    public static void Lines_NoHazards_NamesNone()
    {
        var wreck = Scanned.Wreck(1) with { Hazards = [] };

        var lines = ClosePass.Of(wreck, Scanned.Scanner).Lines;

        Assert.DoesNotContain(":", lines[^1], StringComparison.Ordinal);
    }
}
