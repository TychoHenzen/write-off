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
    [Trait("Example", "E1")]
    public static void Parse_ShippedFile_SellsTwoOrMoreOptionsForEachOfTheSevenNeeds()
    {
        var board = Trading.Relay.Board(3);

        SupplyKind[] needs =
        [
            SupplyKind.Food, SupplyKind.Water, SupplyKind.Oxygen, SupplyKind.Power, SupplyKind.Fuel,
            SupplyKind.SuitStock, SupplyKind.Medical,
        ];
        Assert.Equal(needs, board.Needs);
        Assert.All(board.Needs, need => Assert.True(board.OptionsOf(need).Count >= 2, $"one option for {need}"));
    }

    [Theory]
    [Trait("Example", "E1")]
    [InlineData(1)]
    [InlineData(3)]
    [InlineData(6)]
    [InlineData(30)]
    public static void Parse_ShippedFile_MakesNoOptionTheDearerAndWorseOne(int day)
    {
        var board = Trading.Relay.Board(day);

        // A bigger pack costs less per unit but more at once, and a better food costs more, so no option is beaten.
        Assert.All(board.Needs, need =>
        {
            var options = board.OptionsOf(need);
            Assert.All(options, option => Assert.DoesNotContain(options, other => Beats(other, option)));
        });
    }

    private static bool Beats(SupplyRate other, SupplyRate option) =>
        other != option && other.Price <= option.Price && other.Pack >= option.Pack
        && Quality(other.Grade) >= Quality(option.Grade);

    private static int Quality(FoodGrade grade) =>
        grade switch { FoodGrade.Fresh => 2, FoodGrade.Standard => 1, _ => 0 };

    [Fact]
    public static void Parse_ShippedFile_SellsADayOfFoodWaterAndOxygenInTheStandardPack()
    {
        var board = Trading.Relay.Board(1);

        Assert.Equal(Trading.Survival.DailyFoodKcal, board.OptionsOf(SupplyKind.Food)[0].Pack);
        Assert.Equal(Trading.Survival.DailyWaterLitres, board.OptionsOf(SupplyKind.Water)[0].Pack);
        Assert.Equal(Trading.Survival.DailyOxygenKg, board.OptionsOf(SupplyKind.Oxygen)[0].Pack);
    }

    [Theory]
    [InlineData("\"tender_every_days\": 3", "\"tender_every_days\": 0", "tender_every_days must be above 0")]
    [InlineData("\"notice_seconds\": 8", "\"notice_seconds\": 0", "notice_seconds must be above 0")]
    [InlineData("\"drift\": 0.2", "\"drift\": 1", "drift must be below 1")]
    [InlineData("\"flood_kilograms\": 20000", "\"flood_kilograms\": 0", "market.flood_kilograms must be above 0")]
    [InlineData("\"flood_drop\": 0.4", "\"flood_drop\": 2", "market.flood_drop must be at most 1")]
    [InlineData("\"recovery_days\": 7", "\"recovery_days\": 0", "market.recovery_days must be above 0")]
    [InlineData("\"floor_share\": 0.2", "\"floor_share\": 1", "market.floor_share must be below 1")]
    [InlineData("\"premium\": 1.6", "\"premium\": 1.1", "contracts.premium must beat the market")]
    [InlineData("\"broker_share\": 0.5", "\"broker_share\": 0", "hazmat.broker_share must be above 0")]
    [InlineData("\"kilograms\": 200,", "\"kilograms\": 0,", "contracts.offers.light_alloy.kilograms must")]
    [InlineData("\"light_alloy\", \"grade\"", "\"gold\", \"grade\"", "gold, which no buyer takes")]
    [InlineData("\"channel\": \"copper\"", "\"channel\": \"ferrous\"", "buyers lists ferrous more than once")]
    [InlineData("\"price\": 40", "\"price\": 0", "supplies.Fuel.price must be above 0")]
    [InlineData("\"supply\": \"fuel\"", "\"supply\": \"water\"", "supplies must list Fuel")]
    [InlineData("\"name\": \"Bulk rack\"", "\"name\": \"Canister\"", "supplies lists Oxygen Canister more than once")]
    public static void Parse_BrokenValue_FailsNamingIt(string find, string replace, string problem)
    {
        var message = DataFile.ProblemOf<TradeTunables>("trade.json", new(find, replace));

        Assert.Contains(problem, message, StringComparison.Ordinal);
    }
}
