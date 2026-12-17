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
}
