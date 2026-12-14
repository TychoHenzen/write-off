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
    public static void Of_Hauler_EveryHazardRangeHoldsTheHazardsOfItsKind(int seed)
    {
        var wreck = Scanned.Wreck(seed);

        var hazards = ClosePass.Of(wreck, Scanned.Scanner).Hazards;

        Assert.All(hazards, reading => Assert.InRange(
            wreck.Hazards.Count(name => name == reading.Name),
            reading.Count.Low,
            reading.Count.High));
    }

    [Fact]
    public static void Of_Hauler_ReadsTheFuelAndTheReactor() => Assert.Equal(
        ["fuel", "reactor"],
        ClosePass.Of(Scanned.Wreck(1), Scanned.Scanner).Hazards.Select(reading => reading.Name));

    [Fact]
    [Trait("Example", "E7")]
    public static void Of_NoHazards_StillReadsEveryKindAsARangeFromNone()
    {
        var wreck = Scanned.Wreck(1) with { Hazards = [] };

        var hazards = ClosePass.Of(wreck, Scanned.Scanner).Hazards;

        Assert.Equal(2, hazards.Count);
        Assert.All(hazards, reading => Assert.InRange(0, reading.Count.Low, reading.Count.High));
    }
}
