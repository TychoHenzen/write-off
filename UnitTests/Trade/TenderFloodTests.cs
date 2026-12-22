using WriteOff.Core.Materials;
using WriteOff.Core.Sorting;
using WriteOff.Core.Survival;
using WriteOff.Core.Trade;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Trade;

public sealed class TenderFloodTests
{
    private static readonly StationDay Third = Trading.OnDay(Trading.FirstDay(), 3);

    private static StationDay AfterTwentyTonnesOfSteel()
    {
        var board = Trading.Relay.Board(3);
        return Trading.Tender.Sell(Third, [Trading.Ferrous(Grade.A, 20_000)], board).Day;
    }

    [Fact]
    [Trait("Example", "E7")]
    public static void Board_AfterTwentyTonnesOfSteelInOneCall_ShowsTheFoundrysPriceLower()
    {
        var sold = AfterTwentyTonnesOfSteel();

        var before = Trading.Relay.Board(3).BuyerOf("ferrous");
        var after = Trading.Relay.Board(3, sold.Sales).BuyerOf("ferrous");

        Assert.Equal("Foundry co-op", after.Buyer);
        Assert.True(after.Price < before.Price, $"the price stayed {after.Price}");
        Assert.Equal(before.Price * (1 - Trading.Trade.Market.FloodDrop), after.Price, 9);
    }

    [Fact]
    [Trait("Example", "E7")]
    public static void Board_EachDayAfterTheFlood_ShowsThePriceClimbBackToWhatItWouldHaveBeen()
    {
        var sold = AfterTwentyTonnesOfSteel();

        var shares = Enumerable.Range(3, 8).Select(day => Share(day, sold)).ToList();

        Assert.Equal(shares.Order(), shares);
        Assert.True(shares[0] < shares[1], "the price should be climbing on the next day");
        Assert.Equal(1, shares[^1], 9);
    }

    [Fact]
    [Trait("Example", "E7")]
    public static void Board_AfterTheFlood_LeavesTheOtherBuyersAndTheSuppliesAlone()
    {
        var sold = AfterTwentyTonnesOfSteel();

        var plain = Trading.Relay.Board(4);
        var flooded = Trading.Relay.Board(4, sold.Sales);

        Assert.Equal(plain.Supplies, flooded.Supplies);
        Assert.Equal(plain.BuyerOf("copper"), flooded.BuyerOf("copper"));
        Assert.Contains("(flooded, down", flooded.Text, StringComparison.Ordinal);
        Assert.DoesNotContain("flooded", plain.Text, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Example", "E7")]
    public static void Sell_TheSameStockAfterAFlood_PaysLessThanItDidBefore()
    {
        var sold = AfterTwentyTonnesOfSteel();
        var next = Trading.OnDay(sold, 6);
        StockLot[] steel = [Trading.Ferrous(Grade.A, 1_000)];

        var plain = Trading.Tender.Sell(next with { Sales = [] }, steel, Trading.Relay.Board(6));
        var flooded = Trading.Tender.Sell(next, steel, Trading.Relay.Board(6, next.Sales));

        Assert.True(flooded.Day.Credits < plain.Day.Credits, "a flooded buyer should pay less");
    }

    [Fact]
    public static void Sell_Twice_RecordsEachSaleOnItsDay()
    {
        var sold = AfterTwentyTonnesOfSteel();
        var sixth = Trading.OnDay(sold, 6);

        var again = Trading.Tender.Sell(sixth, [Trading.Ferrous(Grade.B, 500)], Trading.Relay.Board(6, sixth.Sales));

        Assert.Equal([new StreamSale("ferrous", 3, 20_000), new StreamSale("ferrous", 6, 500)], again.Day.Sales);
    }

    private static double Share(int day, StationDay sold) =>
        Trading.Relay.Board(day, sold.Sales).BuyerOf("ferrous").Price
        / Trading.Relay.Board(day).BuyerOf("ferrous").Price;
}
