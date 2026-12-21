using WriteOff.Core.Survival;
using WriteOff.UnitTests.Support;
using Xunit;
namespace WriteOff.UnitTests.Trade;
public sealed class TenderBuyTests
{
    private static readonly StationDay Third = Trading.OnDay(Trading.FirstDay(), 3) with { Credits = 500 };
    private static readonly Core.Trade.PriceBoard Board = Trading.Relay.Board(3);

    public static TheoryData<SupplyKind, string> EveryOption()
    {
        var options = new TheoryData<SupplyKind, string>();
        foreach (var option in Trading.Trade.Supplies)
        {
            options.Add(option.Supply, option.Name);
        }

        return options;
    }

    [Theory]
    [Trait("Example", "E1")]
    [MemberData(nameof(EveryOption))]
    public static void Buy_OnDayThree_AddsAPackOfTheOptionAndTakesItsPrice(SupplyKind kind, string name)
    {
        var option = Board.OptionsOf(kind).Single(pack => pack.Name == name);

        var bought = Trading.Tender.Buy(Third, option).Day;

        Assert.Equal(Third.Credits - option.Price, bought.Credits, 6);
        Assert.Equal(option.AddedTo(Third.Stored), bought.Stored);
        var held = SupplyNeed.Of(kind).InStore;
        Assert.Equal(held(Third.Stored) + option.Pack, held(bought.Stored), 6);
    }

    [Fact]
    [Trait("Example", "E16")]
    public static void Buy_WithTooFewCredits_BuysNothing()
    {
        var poor = Third with { Credits = 1 };

        var result = Trading.Tender.Buy(poor, Board.OptionsOf(SupplyKind.Fuel)[0]);

        Assert.Equal(poor, result.Day);
        Assert.Contains("costs", result.Notice, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Example", "E16")]
    public static void Buy_OnADayTheTenderDoesNotCall_BuysNothing()
    {
        var second = Third with { Number = 2 };

        var result = Trading.Tender.Buy(second, Trading.Relay.Board(2).OptionsOf(SupplyKind.Food)[0]);

        Assert.Equal(second, result.Day);
        Assert.Contains("calls next on day 3", result.Notice, StringComparison.Ordinal);
    }

    [Fact]
    public static void Opening_FirstDay_HoldsTheStartingCredits()
    {
        Assert.Equal(Trading.Trade.StartingCredits, Trading.FirstDay().Credits);
    }
}
