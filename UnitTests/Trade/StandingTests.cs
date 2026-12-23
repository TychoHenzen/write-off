using WriteOff.Core.Materials;
using WriteOff.Core.Sorting;
using WriteOff.Core.Survival;
using WriteOff.Core.Trade;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Trade;

public sealed class StandingTests
{
    private static readonly ContractBook Book = new(Trading.Trade);

    private static StationDay On(int day) => Trading.OnDay(Trading.FirstDay(), day);

    private static StationDay Trusted(int day, string buyer) =>
        On(day) with { Standing = [new BuyerStanding(buyer, 1)] };

    [Fact]
    [Trait("Example", "E6")]
    public static void Open_AKindThatNeedsStandingTheBuyerHasNotGiven_IsNotOffered()
    {
        Assert.DoesNotContain(Book.Open(On(6)), offer => offer.Day == 6);
    }

    [Fact]
    [Trait("Example", "E6")]
    public static void Open_AKindWhoseBuyerTrustsThePlayerEnough_IsOffered()
    {
        var offer = Assert.Single(Book.Open(Trusted(6, "Smelter")), open => open.Day == 6);

        Assert.Equal("copper", offer.Terms.Channel);
    }

    [Fact]
    [Trait("Example", "E6")]
    public static void Open_AnotherBuyersStanding_DoesNotOpenTheKind()
    {
        Assert.DoesNotContain(Book.Open(Trusted(6, "Foundry co-op")), offer => offer.Day == 6);
    }

    [Fact]
    public static void Lapsed_AnOfferNeverOpenToThePlayer_IsNotReported()
    {
        Assert.Equal(string.Empty, Book.Lapsed(On(13)));
    }

    [Fact]
    public static void Sell_ACleanLot_RaisesItsBuyersStanding()
    {
        var lot = new StockLot("copper", Grade.A, 10);

        var sale = Trading.Tender.Sell(On(3).Stowed([lot]), [], Trading.Relay.Board(3));

        Assert.Equal(1, Standings.Of(sale.Day, "Smelter"));
    }

    [Fact]
    public static void Sell_ALotBelowTheCleanGrade_LeavesStandingAlone()
    {
        var lot = new StockLot("copper", Grade.B, 10);

        var sale = Trading.Tender.Sell(On(3).Stowed([lot]), [], Trading.Relay.Board(3));

        Assert.Empty(sale.Day.Standing);
    }

    [Fact]
    public static void Sell_CleanLotsOfTwoChannelsOfOneBuyer_AddUpOnThatBuyer()
    {
        StockLot[] lots = [new("copper", Grade.A, 10), new("light_alloy", Grade.A, 10)];

        var sale = Trading.Tender.Sell(On(3).Stowed(lots), [], Trading.Relay.Board(3));

        Assert.Equal(2, Standings.Of(sale.Day, "Smelter"));
    }

    [Fact]
    [Trait("Example", "E6")]
    public static void Sell_AFilledOffer_RaisesItsBuyersStanding()
    {
        StockLot[] stock = [new("light_alloy", Grade.A, 200)];

        var sale = Trading.Tender.Sell(On(3).Stowed(stock), [], Trading.Relay.Board(3));

        Assert.Equal([3], sale.Day.FilledOffers);
        Assert.Equal(1, Standings.Of(sale.Day, "Smelter"));
    }
}
