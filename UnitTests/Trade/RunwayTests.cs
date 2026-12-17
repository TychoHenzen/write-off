using WriteOff.Core.Materials;
using WriteOff.Core.Sorting;
using WriteOff.Core.Survival;
using WriteOff.UnitTests.Support;
using Xunit;
namespace WriteOff.UnitTests.Trade;
public sealed class RunwayTests
{
    private static readonly Core.Trade.PriceBoard Board = Trading.Relay.Board(1);

    // The stores of exactly this many days of food, water and oxygen, and no credits.
    private static StationDay Stored(int days) =>
        Trading.FirstDay() with
        {
            Credits = 0,
            Stored = new Supplies
            {
                FoodKcal = days * Trading.Survival.DailyFoodKcal,
                WaterLitres = days * Trading.Survival.DailyWaterLitres,
                OxygenKg = days * Trading.Survival.DailyOxygenKg,
            },
        };

    // What one more day of every supply costs at the board.
    private static double DayCost() =>
        Board.PackOf(SupplyKind.Food).Price + Board.PackOf(SupplyKind.Water).Price
        + Board.PackOf(SupplyKind.Oxygen).Price;

    [Theory]
    [Trait("Example", "E15")]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(6)]
    public static void Days_NoCredits_IsTheDaysTheStoresLast(int days) =>
        Assert.Equal(days, Trading.Runway.Days(Stored(days), Board));

    [Fact]
    [Trait("Example", "E15")]
    public static void Days_CreditsForExtraDays_AddThoseDaysToTheStores()
    {
        var day = Stored(3) with { Credits = (3 * DayCost()) + 1 };

        Assert.Equal(6, Trading.Runway.Days(day, Board));
    }

    [Fact]
    [Trait("Example", "E15")]
    public static void Days_CreditsShortOfAnotherDay_DoNotCountIt()
    {
        var day = Stored(3) with { Credits = DayCost() - 1 };

        Assert.Equal(3, Trading.Runway.Days(day, Board));
    }

    [Fact]
    [Trait("Example", "E15")]
    public static void Days_StockWaitingForTheTender_DoesNotCountBecauseNoSaleIsMade()
    {
        var day = Stored(2) with { Stock = Stockroom.Empty.Plus([Trading.Ferrous(Grade.A, 50_000)]) };

        Assert.Equal(2, Trading.Runway.Days(day, Board));
    }

    [Fact]
    public static void Days_MoreOfOneStoreThanTheOthers_IsSetByTheScarcest()
    {
        var day = Stored(5) with { Stored = Stored(5).Stored with { OxygenKg = Trading.Survival.DailyOxygenKg * 2 } };

        Assert.Equal(2, Trading.Runway.Days(day, Board));
    }
}
