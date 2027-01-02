using WriteOff.Core.Readouts;
using WriteOff.Core.Survival;
using WriteOff.Core.Trade;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Trade;

public sealed class SupplyScreenTests
{
    private static readonly PriceBoard Board = Trading.Relay.Board(3);

    private static readonly StationDay Third = Trading.OnDay(Trading.FirstDay(), 3);

    private static string[] Lines(SupplyCursor cursor) =>
        new SupplyScreen(Trading.Survival).Of(Third, Board, cursor).Split('\n');

    [Fact]
    [Trait("Example", "E1")]
    public static void Of_TheCall_ListsSevenNeedsWithWhatIsInStore()
    {
        var needs = Lines(default).Skip(2).Where((_, at) => at % 2 == 0);

        string[] expected =
        [
            "Food: 5 days in store, each pack is 1 day",
            "Water: 5 days in store",
            "Oxygen: 5 days in store",
            "Power: 5 days in store",
            "Shuttle fuel: 200 kg in store",
            "Suit and tool stock: 5 days in store",
            "Medical: 0 treatments in store, used only after an injury",
        ];
        Assert.Equal(expected, needs);
    }

    [Fact]
    [Trait("Example", "E1")]
    public static void Of_TheCall_OffersEveryOptionOfEachNeedWithItsPrice()
    {
        var rows = Lines(default).Skip(2).Where((_, at) => at % 2 == 1).ToList();

        Assert.All(
            Board.Needs.Zip(rows),
            pair => Assert.All(
                Board.OptionsOf(pair.First),
                option =>
                {
                    Assert.Contains(option.Name, pair.Second, StringComparison.Ordinal);
                    var price = Wording.Invariant($"{option.Price:0.0} cr");
                    Assert.Contains(price, pair.Second, StringComparison.Ordinal);
                }));
    }

    [Fact]
    [Trait("Example", "E1")]
    public static void Of_TheCall_SaysWhatSetsTheOptionsApart()
    {
        var lines = Lines(default);

        Assert.Contains("+1 morale", lines[3], StringComparison.Ordinal);
        Assert.Contains("-1 morale", lines[3], StringComparison.Ordinal);
        Assert.Contains("Bulk tank, 5 days", lines[5], StringComparison.Ordinal);
        Assert.Contains("20% cheaper", lines[5], StringComparison.Ordinal);
        Assert.Contains("Trauma bag, 4 treatments", lines[15], StringComparison.Ordinal);
        Assert.Contains("skip costs nothing", lines[1], StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Example", "E1")]
    public static void Of_TheCall_ShowsWhichOptionsTheCreditsCanAfford()
    {
        var noCredits = new SupplyScreen(Trading.Survival).Of(
            Third with { Credits = 0 },
            Board,
            default);

        Assert.All(
            Board.Supplies,
            option => Assert.Contains(
                Wording.Invariant($"short {option.Price:0.0} cr"),
                noCredits,
                StringComparison.Ordinal));
    }

    [Fact]
    public static void Of_ACursor_MarksTheOneOptionItIsOn()
    {
        var lines = Lines(new SupplyCursor(1, 1));

        var marked = lines.Where(line => line.Contains('[', StringComparison.Ordinal)).Single();
        Assert.Equal(lines[5], marked);
        Assert.Contains("[Bulk tank, 5 days:", marked, StringComparison.Ordinal);
    }
}
