using WriteOff.Core.Materials;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;
namespace WriteOff.UnitTests.Trade;
public sealed class TenderSellTests
{
    private static readonly Core.Survival.StationDay Third = Trading.OnDay(Trading.FirstDay(), 3);
    private static readonly Core.Trade.PriceBoard Board = Trading.Relay.Board(3);

    [Fact]
    [Trait("Example", "E16")]
    public static void Sell_OnDayThree_PaysEachLotItsBuyersPriceAndEmptiesTheStock()
    {
        var held = Third with { Stock = Stockroom.Empty.Plus([Trading.Ferrous(Grade.A, 1_000)]) };
        StockLot copper = new("copper", Grade.A, 20);

        var sale = Trading.Tender.Sell(held, [copper], Board);

        var paid = (1_000 * Board.BuyerOf("ferrous").Price) + (20 * Board.BuyerOf("copper").Price);
        Assert.Equal(held.Credits + paid, sale.Day.Credits, 6);
        Assert.True(sale.Day.Stock.IsEmpty, "the Tender should take the stock the station held");
        Assert.Contains("Foundry co-op", sale.Notice, StringComparison.Ordinal);
        Assert.Contains("Smelter", sale.Notice, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Example", "E16")]
    public static void Sell_GradesOfOneStream_PayTheirShareOfTheGradeAPrice()
    {
        var gradeA = Trading.Tender.Sell(Third, [Trading.Ferrous(Grade.A, 100)], Board).Day.Credits - Third.Credits;
        var gradeB = Trading.Tender.Sell(Third, [Trading.Ferrous(Grade.B, 100)], Board).Day.Credits - Third.Credits;

        Assert.Equal(gradeA * Trading.Trade.GradePrices.B, gradeB, 6);
        Assert.True(gradeB < gradeA, "grade B should pay less than grade A");
    }

    [Fact]
    [Trait("Example", "E16")]
    public static void Sell_PartsFluidsAndMixedScrap_GoToTheirOwnBuyer()
    {
        StockLot[] lots = [new("parts", null, 50), new("fluids", null, 30), new("mixed_scrap", null, 200)];

        var notice = Trading.Tender.Sell(Third, lots, Board).Notice;

        Assert.Contains("Parts dealer", notice, StringComparison.Ordinal);
        Assert.Contains("The Tender", notice, StringComparison.Ordinal);
        Assert.Contains("Foundry co-op", notice, StringComparison.Ordinal);
    }

    [Theory]
    [Trait("Example", "E16")]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(4)]
    [InlineData(5)]
    public static void Sell_OnADayTheTenderDoesNotCall_SellsNothingAndSaysWhenItCallsNext(int day)
    {
        var today = Trading.OnDay(Trading.FirstDay(), day);

        var sale = Trading.Tender.Sell(today, [Trading.Ferrous(Grade.A, 100)], Trading.Relay.Board(day));

        Assert.Equal(today, sale.Day);
        Assert.Contains("does not call", sale.Notice, StringComparison.Ordinal);
    }

    [Fact]
    public static void Sell_NothingSorted_SaysSo()
    {
        var sale = Trading.Tender.Sell(Third, [], Board);

        Assert.Equal(Third, sale.Day);
        Assert.Equal("You have no sorted stock to sell", sale.Notice);
    }
}
