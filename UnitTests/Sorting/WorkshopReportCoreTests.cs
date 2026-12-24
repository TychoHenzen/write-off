using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

/// <summary>The broker offers a price for a sealed data core on the workshop bench, and half once it is read.</summary>
public sealed class WorkshopReportCoreTests
{
    private static readonly WorkshopDesk Desk = new("MouseLeft")
    {
        ReadKey = "5",
        Broker = Trading.Trade.Broker,
    };

    [Fact]
    [Trait("Example", "E4")]
    public static void Text_ASealedCore_NamesTheBrokersOfferAndWhatReadingItCosts()
    {
        var report = Report(Sealed());

        Assert.Equal(
            "Workshop bench\ncore-1: data core, sealed. The broker offers 400 credits\n" +
            "Press 5 to read it, and the broker then offers 200 credits",
            report.Text);
    }

    [Fact]
    [Trait("Example", "E4")]
    public static void Text_ACoreThatWasRead_NamesTheHalvedOffer() =>
        Assert.Equal(
            "Workshop bench\ncore-1: data core, read. The broker offers 200 credits",
            Report(Read()).Text);

    [Fact]
    [Trait("Example", "E4")]
    public static void Lots_ASealedCoreAndOneThatWasRead_AreEachPricedAtTheBrokersOffer()
    {
        var sealedLot = Assert.Single(Report(Sealed()).Lots);
        var readLot = Assert.Single(Report(Read()).Lots);

        var board = Trading.Relay.Board(3);
        Assert.Equal(400, board.Worth(sealedLot));
        Assert.Equal(200, board.Worth(readLot));
        Assert.Equal("the broker", board.BuyerNameOf(readLot));
    }

    [Fact]
    [Trait("Example", "E4")]
    public static void Sell_ACore_PaysTheBrokersOfferAndNamesTheBroker()
    {
        var third = Trading.OnDay(Trading.FirstDay(), 3);
        var lot = Assert.Single(Report(Read()).Lots);

        var sale = Trading.Tender.Sell(third, [lot], Trading.Relay.Board(3));

        Assert.Equal(third.Credits + 200, sale.Day.Credits, 6);
        Assert.Contains("to the broker for 200", sale.Notice, StringComparison.Ordinal);
    }

    [Fact]
    public static void Of_NoBroker_TreatsACoreLikeAnyOtherPiece()
    {
        var report = WorkshopReport.Of(Drops.Workshop, [Sealed()], new WorkshopDesk("MouseLeft"));

        Assert.Empty(report.Cores);
        Assert.Empty(report.Lots);
        Assert.Equal(["core-1: nothing to install"], report.Others);
    }

    private static WorkshopReport Report(params Piece[] inside) => WorkshopReport.Of(Drops.Workshop, inside, Desk);

    private static Piece Sealed() => new([CoreOf(Drops.Part("core-1", 3, 0))]);

    private static Piece Read() => new([CoreOf(Drops.Part("core-1", 3, 0)) with { Opened = true }]);

    private static Part CoreOf(Part part) => part with { Look = Computers.DataCore };
}
