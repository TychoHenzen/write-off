using WriteOff.Core.Readouts;
using WriteOff.Core.Survival;
using WriteOff.UnitTests.Support;
using Xunit;
namespace WriteOff.UnitTests.Trade;
public sealed class PriceRelayTests
{
    [Fact]
    [Trait("Example", "E16")]
    public static void Board_NextDay_ChangesEveryBuyersPriceAndEveryPack()
    {
        var today = Trading.Relay.Board(1);
        var tomorrow = Trading.Relay.Board(2);

        Assert.All(
            today.Buyers.Zip(tomorrow.Buyers),
            pair => Assert.NotEqual(pair.First.Price, pair.Second.Price));
        Assert.All(
            today.Supplies.Zip(tomorrow.Supplies),
            pair => Assert.NotEqual(pair.First.Price, pair.Second.Price));
    }

    [Fact]
    public static void Board_SameDayTwice_GivesTheSamePrices()
    {
        var first = Trading.Relay.Board(4);
        var again = Trading.Relay.Board(4);

        Assert.Equal(first.Buyers, again.Buyers);
        Assert.Equal(first.Supplies, again.Supplies);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(7)]
    public static void Board_AnyDay_KeepsEachPriceWithinTheDriftOfItsBase(int day)
    {
        var board = Trading.Relay.Board(day);
        var drift = Trading.Trade.Drift;

        foreach (var (priced, base1) in board.Buyers.Zip(Trading.Trade.Buyers))
        {
            Assert.InRange(priced.Price, base1.Price * (1 - drift), base1.Price * (1 + drift));
        }
        foreach (var (priced, base1) in board.Supplies.Zip(Trading.Trade.Supplies))
        {
            Assert.InRange(priced.Price, base1.Price * (1 - drift), base1.Price * (1 + drift));
        }
    }

    [Fact]
    public static void Board_AnyDay_NamesTheBuyersAndTheDay()
    {
        var text = Trading.Relay.Board(2).Text;

        Assert.StartsWith("Price board, day 2\n", text, StringComparison.Ordinal);
        Assert.Contains("Ferrous: Foundry co-op", text, StringComparison.Ordinal);
        Assert.Contains("Tender sells 2,750 kcal of food", text, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Example", "E1")]
    public static void Board_AnyDay_ListsEveryNeedsOptionsWithTheirPrices()
    {
        var board = Trading.Relay.Board(2);
        var fresh = board.OptionsOf(SupplyKind.Food).Single(option => option.Grade == FoodGrade.Fresh);
        var crate = board.OptionsOf(SupplyKind.SuitStock)[1];

        var text = board.Text;

        Assert.Contains(Wording.Invariant($"Fresh food {fresh.Price:0.0}"), text, StringComparison.Ordinal);
        Assert.Contains(Wording.Invariant($"5 kits {crate.Price:0.0}"), text, StringComparison.Ordinal);
        Assert.Contains("Medical: 1 treatment", text, StringComparison.Ordinal);
        Assert.Contains("Shuttle fuel: 100 kg", text, StringComparison.Ordinal);
    }

    [Fact]
    public static void Board_AnyDay_DriftsTheOptionsOfOneNeedAlike()
    {
        var board = Trading.Relay.Board(5);

        var ratios = board.Supplies.Zip(Trading.Trade.Supplies, (priced, base1) => priced.Price / base1.Price);

        var byNeed = board.Supplies.Zip(ratios).GroupBy(pair => pair.First.Supply, pair => pair.Second);
        Assert.All(byNeed, need => Assert.All(need, ratio => Assert.Equal(need.First(), ratio, 9)));
    }
}
