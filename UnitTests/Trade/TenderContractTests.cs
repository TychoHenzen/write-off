using WriteOff.Core.Materials;
using WriteOff.Core.Sorting;
using WriteOff.Core.Survival;
using WriteOff.Core.Trade;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Trade;

public sealed class TenderContractTests
{
    private static readonly StockLot Alloy = new("light_alloy", Grade.A, 200);

    private static StationDay On(int day) => Trading.OnDay(Trading.FirstDay(), day);

    private static TradeResult Sell(StationDay today, params StockLot[] lots) =>
        Trading.Tender.Sell(today, lots, Trading.Relay.Board(today.Number, today.Sales));

    [Theory]
    [Trait("Example", "E6")]
    [InlineData(6)]
    [InlineData(9)]
    public static void Sell_TheOfferedStockByTheDeadline_PaysTheOfferedPrice(int day)
    {
        var today = On(day);
        var offer = new ContractBook(Trading.Trade).Open(today).Single(open => open.Day == 3);

        var sale = Sell(today, Alloy);

        Assert.Equal(today.Credits + offer.Pays, sale.Day.Credits, 6);
        Assert.Contains($"Filled the offer of {offer.Text}", sale.Notice, StringComparison.Ordinal);
        Assert.Equal([3], sale.Day.FilledOffers);
    }

    [Fact]
    [Trait("Example", "E6")]
    public static void Sell_TheOfferedStockAfterTheDeadline_CannotFillTheLapsedOffer()
    {
        var sale = Sell(On(12), Alloy);

        Assert.DoesNotContain(3, sale.Day.FilledOffers);
    }

    [Fact]
    [Trait("Example", "E6")]
    public static void Sell_WithoutTakingTheOffer_LosesNothingAndTheOfferLapses()
    {
        var ignored = Sell(On(9), new StockLot("copper", Grade.A, 20)).Day;

        var dawn = Trading.OnDay(ignored, 10);

        var market = Trading.Relay.Board(9).Worth(new StockLot("copper", Grade.A, 20));
        Assert.Equal(On(9).Credits + market, ignored.Credits, 6);
        Assert.DoesNotContain(new ContractBook(Trading.Trade).Open(dawn), offer => offer.Day == 3);
        Assert.Contains("lapsed", new ContractBook(Trading.Trade).Lapsed(dawn), StringComparison.Ordinal);
    }

    [Fact]
    public static void Sell_LessThanTheOfferAsks_SellsItOnTheMarket()
    {
        var today = On(6);
        var short150 = Alloy with { Kilograms = 150 };

        var sale = Sell(today, short150);

        Assert.Equal(today.Credits + Trading.Relay.Board(6).Worth(short150), sale.Day.Credits, 6);
        Assert.Empty(sale.Day.FilledOffers);
    }

    [Fact]
    public static void Sell_OfferedStockWithMore_SellsOnlyTheRestOnTheMarket()
    {
        var today = On(6);
        var offer = new ContractBook(Trading.Trade).Open(today).Single(open => open.Day == 3);

        var sale = Sell(today, Alloy with { Kilograms = 250 });

        var rest = Trading.Relay.Board(6).Worth(Alloy with { Kilograms = 50 });
        Assert.Equal(today.Credits + offer.Pays + rest, sale.Day.Credits, 6);
    }

    [Fact]
    public static void Sell_AFilledOffer_LeavesNoSaleToWeighOnThePrice()
    {
        var sale = Sell(On(6), Alloy);

        Assert.Empty(sale.Day.Sales);
    }

    [Fact]
    public static void Sell_AnOfferAlreadyFilled_IsNotFilledAgain()
    {
        var first = Sell(On(6), Alloy).Day;

        var again = Sell(Trading.OnDay(first, 9), Alloy);

        Assert.Equal([3], again.Day.FilledOffers.Where(day => day == 3));
    }
}
