using WriteOff.Core.Sorting;
using WriteOff.Core.Survival;
using WriteOff.Core.Trade;
using WriteOff.UnitTests.Support;
using Xunit;
namespace WriteOff.UnitTests.Trade;
public sealed class TradeTunablesTests
{
    [Fact]
    public static void Parse_ShippedFile_HasOneBuyerForEveryStreamAndForPartsFluidsAndMixedScrap()
    {
        var sorting = DataFile.Load<SortingRules>("sorting.json");

        var channels = Trading.Trade.Buyers.Select(buyer => buyer.Channel).Order().ToList();

        string[] others = [ReportStock.Parts, ReportStock.Fluids, ReportStock.MixedScrap];
        Assert.Equal([.. sorting.MaterialIds.Concat(others).Order()], channels);
    }

    [Fact]
    public static void Parse_ShippedFile_SellsEachSupplyTheDayNeedsAndFuel()
    {
        var kinds = Trading.Trade.Supplies.Select(supply => supply.Supply).Order();

        Assert.Equal(Enum.GetValues<SupplyKind>().Order(), kinds);
    }

    [Fact]
    public static void Parse_ShippedFile_SellsADayOfFoodWaterAndOxygenInOnePack()
    {
        var board = Trading.Relay.Board(1);

        Assert.Equal(Trading.Survival.DailyFoodKcal, board.PackOf(SupplyKind.Food).Pack);
        Assert.Equal(Trading.Survival.DailyWaterLitres, board.PackOf(SupplyKind.Water).Pack);
        Assert.Equal(Trading.Survival.DailyOxygenKg, board.PackOf(SupplyKind.Oxygen).Pack);
    }

    [Theory]
    [InlineData("\"tender_every_days\": 3", "\"tender_every_days\": 0", "tender_every_days must be above 0")]
    [InlineData("\"notice_seconds\": 8", "\"notice_seconds\": 0", "notice_seconds must be above 0")]
    [InlineData("\"drift\": 0.2", "\"drift\": 1", "drift must be below 1")]
    [InlineData("\"channel\": \"copper\"", "\"channel\": \"ferrous\"", "buyers lists ferrous more than once")]
    [InlineData("\"price\": 40", "\"price\": 0", "supplies.Fuel.price must be above 0")]
    [InlineData("\"supply\": \"fuel\"", "\"supply\": \"water\"", "supplies must list Fuel")]
    public static void Parse_BrokenValue_FailsNamingIt(string find, string replace, string problem)
    {
        var message = DataFile.ProblemOf<TradeTunables>("trade.json", new(find, replace));

        Assert.Contains(problem, message, StringComparison.Ordinal);
    }
}
