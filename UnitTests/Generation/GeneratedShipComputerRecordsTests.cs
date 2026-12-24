using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>
/// The records every ship's computer keeps, and how a dead computer holds them: the screen waits for a power cell, and
/// the data core stores the same words.
/// </summary>
public sealed class GeneratedShipComputerRecordsTests
{
    [Fact]
    [Trait("Example", "E3")]
    public static void Define_NothingInItsPastAndNoNote_ItsScreenListsOnlyTheShipsOwnRecords()
    {
        var screen = Assert.Single(OnScreen(Hauled.Bare));

        var headings = screen.Text.Split("\n\n").Select(entry => entry.Split('\n')[0]);
        Assert.Equal(["MAINTENANCE RECORD", "NAV HISTORY", "CREW ROSTER"], headings);
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void Define_AnyShip_ItsScreenWaitsForAPowerCellAndItsDataCoreStoresTheSameRecords()
    {
        var screen = Assert.Single(OnScreen(Hauled.Burnt));
        var core = Assert.Single(Hauled.Definition(Hauled.Burnt).Parts, part => part.Look == Computers.DataCore);

        var stored = Assert.Single(core.Signs);

        Assert.True(screen.NeedsPower);
        Assert.Equal(SignFacing.Stored, stored.Facing);
        Assert.Equal(screen.Text, stored.Text);
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void Documents_Ship_ListsMaintenanceRecordAndNavHistoryWithRingCoordinatesThatAgreeWithIt()
    {
        var burnt = Hauled.Ship(Hauled.Burnt);
        var bare = Hauled.Ship(Hauled.Bare);

        var nav = Single(burnt, DocumentKind.NavHistory);

        Assert.Contains("Engineering rewired after the fire", Single(burnt, DocumentKind.MaintenanceRecord));
        Assert.Contains($"{burnt.Modules.Count} modules", Single(burnt, DocumentKind.MaintenanceRecord));
        Assert.Contains("No repairs on file", Single(bare, DocumentKind.MaintenanceRecord));
        Assert.Matches(@"^(Fix \d: \d+,000 km from the planet, bearing \d+ deg\n?){3}$", nav);
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void Documents_ShipWithPods_CountsThePodsAmongItsModules()
    {
        var podded = Enumerable.Range(1, 200).Select(Hauled.Ship).First(ship => ship.Pods.Count > 0);

        var record = Single(podded, DocumentKind.MaintenanceRecord);

        Assert.Contains($"{podded.Modules.Count + podded.Pods.Count} modules", record);
    }

    private static IReadOnlyList<PartSign> OnScreen(int seed) => Hauled.Named(Hauled.Definition(seed), "reactor4-")
        .Single(part => part.Look == Computers.Terminal).Signs;

    private static string Single(GeneratedShip ship, DocumentKind kind) =>
        ship.Documents.Single(document => document.Kind == kind).Text;
}
