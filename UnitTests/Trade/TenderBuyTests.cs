using WriteOff.Core.Survival;
using WriteOff.UnitTests.Support;
using Xunit;
namespace WriteOff.UnitTests.Trade;
public sealed class TenderBuyTests
{
    private static readonly StationDay Third = Trading.OnDay(Trading.FirstDay(), 3) with { Credits = 500 };
    private static readonly Core.Trade.PriceBoard Board = Trading.Relay.Board(3);

    [Theory]
    [Trait("Example", "E16")]
    [InlineData(SupplyKind.Food)]
    [InlineData(SupplyKind.Water)]
    [InlineData(SupplyKind.Oxygen)]
    [InlineData(SupplyKind.Fuel)]
    public static void Buy_OnDayThree_AddsAPackOfTheSupplyAndTakesItsPrice(SupplyKind kind)
    {
        var pack = Board.PackOf(kind);

        var bought = Trading.Tender.Buy(Third, kind, Board).Day;

        Assert.Equal(Third.Credits - pack.Price, bought.Credits, 6);
        Assert.Equal(Third.Stored.Plus(kind, pack.Pack), bought.Stored);
    }

    [Fact]
    [Trait("Example", "E16")]
    public static void Buy_WithTooFewCredits_BuysNothing()
    {
        var poor = Third with { Credits = 1 };

        var result = Trading.Tender.Buy(poor, SupplyKind.Fuel, Board);

        Assert.Equal(poor, result.Day);
        Assert.Contains("costs", result.Notice, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Example", "E16")]
    public static void Buy_OnADayTheTenderDoesNotCall_BuysNothing()
    {
        var second = Third with { Number = 2 };

        var result = Trading.Tender.Buy(second, SupplyKind.Food, Trading.Relay.Board(2));

        Assert.Equal(second, result.Day);
        Assert.Contains("calls next on day 3", result.Notice, StringComparison.Ordinal);
    }

    [Fact]
    public static void Opening_FirstDay_HoldsTheStartingCredits()
    {
        Assert.Equal(Trading.Trade.StartingCredits, Trading.FirstDay().Credits);
    }
}
