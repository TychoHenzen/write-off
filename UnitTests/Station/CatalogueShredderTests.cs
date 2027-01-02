using WriteOff.Core.Station;
using WriteOff.Core.Survival;
using WriteOff.Core.Trade;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Station;

public sealed class CatalogueShredderTests
{
    private const int Shredder = 3;

    private static readonly StationDay Third = Trading.OnDay(Trading.FirstDay(), 3) with { Credits = 1000 };
    private static readonly PriceBoard Board = Trading.Relay.Board(3);

    [Fact]
    [Trait("Example", "E5")]
    public static void Of_TheTenderCalls_ListsTheShredderAt800CreditsWithItsNightlyPower()
    {
        var page = Trading.Shelf.Of(Third, Board, 0);

        Assert.Contains("Shredder: 800 cr", page, StringComparison.Ordinal);
        Assert.Contains("uses 24 kWh of power on each night it runs", page, StringComparison.Ordinal);
    }

    [Fact]
    public static void Of_TheCursorOnTheShredder_BracketsItsRowAndNoOther()
    {
        var lines = Trading.Shelf.Of(Third, Board, Shredder).Split('\n');

        Assert.Equal("[Shredder: 800 cr, affordable]", Assert.Single(lines, line => line.StartsWith('[')));
    }

    [Fact]
    [Trait("Example", "E5")]
    public static void Buy_WithAThousandCredits_TakesTheShredderForTheRestAndMarksItInstalled()
    {
        var bought = Trading.Shelf.Buy(Third, Shredder);

        Assert.Equal(200, bought.Day.Credits, 6);
        Assert.Contains(ShredderTunables.Id, bought.Day.Modules);
        var page = Trading.Shelf.Of(bought.Day, Board, 0);
        Assert.Contains("Shredder: installed, switched on", page, StringComparison.Ordinal);
    }

    [Fact]
    public static void Buy_TheShredder_SortsItsHopperTonightWhileSwitchedOn() =>
        Assert.Equal(
            "Built Shredder for 800 cr. It sorts its hopper tonight, while switched on",
            Trading.Shelf.Buy(Third, Shredder).Notice);

    [Fact]
    public static void Buy_AShredderTheStationHolds_BuildsNoSecondOne()
    {
        var built = Trading.Shelf.Buy(Third, Shredder).Day;

        var again = Trading.Shelf.Buy(built, Shredder);

        Assert.Equal(built, again.Day);
        Assert.Equal("Shredder is installed already", again.Notice);
    }

    [Fact]
    public static void Buy_TheShredderWithTooFewCredits_BuildsNothing()
    {
        var poor = Third with { Credits = 799 };

        var bought = Trading.Shelf.Buy(poor, Shredder);

        Assert.Equal(poor, bought.Day);
        Assert.Equal("Shredder costs 800 cr and you hold 799 cr", bought.Notice);
    }

    [Fact]
    public static void Buy_TheShredderOnADayTheTenderDoesNotCall_BuildsNothing()
    {
        var away = Trading.OnDay(Third, 4);

        Assert.Equal(away, Trading.Shelf.Buy(away, Shredder).Day);
    }
}
