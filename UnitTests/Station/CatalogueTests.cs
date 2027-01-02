using WriteOff.Core.Station;
using WriteOff.Core.Survival;
using WriteOff.Core.Trade;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Station;

public sealed class CatalogueTests
{
    private static readonly StationDay Third = Trading.OnDay(Trading.FirstDay(), 3) with { Credits = 700 };
    private static readonly PriceBoard Board = Trading.Relay.Board(3);

    [Fact]
    [Trait("Example", "E2")]
    public static void Of_AWaterBillOf50CreditsADay_ShowsTheRecyclerOf600CreditsPayingBackIn12Days()
    {
        var dear = Board with { Supplies = [.. Board.Supplies.Select(Dearer)] };
        var recycler = Recycler(600) with { Saves = 1, RunningKits = 0 };
        var shelf = Shelf(recycler);

        var page = shelf.Of(Third, dear, 0);

        Assert.Contains("Water recycler: 600 cr, pays back in 12 days", page, StringComparison.Ordinal);
    }

    [Fact]
    public static void Of_TheShippedRecycler_StartsAtAboutTwelveDaysAtTheBasePrices()
    {
        var base3 = Board with { Supplies = Trading.Trade.Supplies };

        var page = Trading.Shelf.Of(Third, base3, 0);

        Assert.Contains("Water recycler: 58 cr, pays back in 12 days", page, StringComparison.Ordinal);
    }

    [Fact]
    public static void Of_TheCursor_StandsInSquareBracketsOnItsModule()
    {
        var lines = Trading.Shelf.Of(Third, Board, 1).Split('\n');

        Assert.Single(lines, line => line.StartsWith('['));
        Assert.StartsWith("[Electrolysis unit: ", lines.Single(line => line.StartsWith('[')), StringComparison.Ordinal);
    }

    [Fact]
    public static void Of_ABuiltModule_ReadsInstalledInPlaceOfAPayback()
    {
        var built = Third with { Modules = ["water_recycler"] };

        var page = Trading.Shelf.Of(built, Board, 0);

        Assert.Contains("Water recycler: installed", page, StringComparison.Ordinal);
        Assert.DoesNotContain("Water recycler: 58", page, StringComparison.Ordinal);
    }

    [Fact]
    public static void Of_AModuleWhoseStockCostsMoreThanItMakes_NeverPaysForItself()
    {
        var shelf = Shelf(Recycler(600) with { RunningKits = 100 });

        var page = shelf.Of(Third, Board, 0);

        Assert.Contains("Water recycler: 600 cr, never pays for itself", page, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Example", "E2")]
    public static void Of_WithoutEnoughCredits_ShowsTheShortfallForEachModuleAndTheShredder()
    {
        var page = Trading.Shelf.Of(Third with { Credits = 0 }, Board, 0);

        Assert.Contains("Water recycler: 58 cr, pays back in 12 days, short 58 cr", page, StringComparison.Ordinal);
        Assert.Contains("Shredder: 800 cr, short 800 cr", page, StringComparison.Ordinal);
    }

    private static StationModule Recycler(double price) =>
        Trading.Modules.Modules[0] with { Price = price };

    private static Catalogue Shelf(StationModule module) =>
        new(Trading.Modules with { Modules = [module] }, Trading.Tender, Trading.Survival);

    // 50 credits for the 4 litres a day uses.
    private static SupplyRate Dearer(SupplyRate rate) =>
        rate.Supply == SupplyKind.Water && rate.Pack == 4 ? rate with { Price = 50 } : rate;
}
