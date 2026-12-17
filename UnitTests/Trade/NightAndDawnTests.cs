using WriteOff.Core.Survival;
using WriteOff.Core.Trade;
using WriteOff.UnitTests.Support;
using Xunit;
namespace WriteOff.UnitTests.Trade;
public sealed class NightAndDawnTests
{
    private static readonly StationDay First = Trading.FirstDay();

    [Fact]
    [Trait("Example", "E15")]
    public static void Of_Night_HeadlinesTheRunwayInDaysAfterTheDay()
    {
        var runway = Trading.Runway.Days(First, Trading.Relay.Board(1));

        var lines = NightReadout.Of(First, runway, Trading.Trade).Split('\n');

        Assert.Equal("Night, day 1", lines[0]);
        Assert.Equal($"Runway: {runway} days", lines[1]);
    }

    [Fact]
    [Trait("Example", "E15")]
    public static void Of_Night_WithOneDayLeftSaysDayNotDays()
    {
        var lines = NightReadout.Of(First, 1, Trading.Trade).Split('\n');

        Assert.Equal("Runway: 1 day", lines[1]);
    }

    [Fact]
    [Trait("Example", "E15")]
    public static void Of_Night_ShowsCreditsAndWhenTheTenderCallsNext()
    {
        var text = NightReadout.Of(First, 6, Trading.Trade);

        Assert.Contains("Credits: 100 cr", text, StringComparison.Ordinal);
        Assert.Contains("The Tender calls on day 3", text, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Example", "E15")]
    public static void EndDay_Night_MakesTheNextDawnDayTwo()
    {
        var next = new Upkeep(Trading.Survival).EndDay(First);

        var dawn = DawnReadout.Of(Trading.Relay.Board(next.Number), Trading.Trade);

        Assert.StartsWith("Dawn, day 2\n", dawn, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Example", "E15")]
    public static void Of_Dawn_ReadsTheDaysPricesFromTheBoard()
    {
        var board = Trading.Relay.Board(2);

        var dawn = DawnReadout.Of(board, Trading.Trade);

        Assert.Contains(board.Text, dawn, StringComparison.Ordinal);
        Assert.Contains("The Tender calls on day 3", dawn, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Example", "E16")]
    public static void Of_DawnOnATenderDay_SaysTheTenderCallsToday()
    {
        var dawn = DawnReadout.Of(Trading.Relay.Board(3), Trading.Trade);

        Assert.Contains("The Tender calls today", dawn, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Example", "E16")]
    public static void Of_Tender_ListsTheStockWhatItPaysAndEachPack()
    {
        var board = Trading.Relay.Board(3);
        var stock = Core.Sorting.Stockroom.Empty.Plus([Trading.Ferrous(Core.Materials.Grade.B, 100)]);

        var text = TenderReadout.Of(Trading.OnDay(First, 3), stock, board);

        Assert.Contains("100 kg ferrous, grade B", text, StringComparison.Ordinal);
        Assert.Contains("from Foundry co-op", text, StringComparison.Ordinal);
        Assert.Contains("A pack of food:", text, StringComparison.Ordinal);
        Assert.Contains("A pack of fuel:", text, StringComparison.Ordinal);
    }

    [Fact]
    public static void Of_TenderWithNoStock_SaysThereIsNoneToSell()
    {
        var text = TenderReadout.Of(Trading.OnDay(First, 3), Core.Sorting.Stockroom.Empty, Trading.Relay.Board(3));

        Assert.Contains("No sorted stock to sell", text, StringComparison.Ordinal);
    }
}
