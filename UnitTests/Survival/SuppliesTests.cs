using WriteOff.Core.Survival;
using Xunit;

namespace WriteOff.UnitTests.Survival;

public sealed class SuppliesTests
{
    private static readonly Supplies Empty = new() { FoodKcal = 0, WaterLitres = 0, OxygenKg = 0 };

    private static readonly Supplies Mixed =
        Empty.PlusMeals(FoodGrade.Standard, 600)
            .PlusMeals(FoodGrade.Fresh, 300)
            .PlusMeals(FoodGrade.RationBricks, 100);

    [Theory]
    [InlineData(SupplyKind.Food)]
    [InlineData(SupplyKind.Water)]
    [InlineData(SupplyKind.Oxygen)]
    [InlineData(SupplyKind.Fuel)]
    [InlineData(SupplyKind.Power)]
    [InlineData(SupplyKind.SuitStock)]
    [InlineData(SupplyKind.Medical)]
    public static void Plus_AnyNeed_AddsToThatStoreAlone(SupplyKind kind)
    {
        var stored = Empty.Plus(kind, 5);

        Assert.All(
            Enum.GetValues<SupplyKind>(),
            other => Assert.Equal(other == kind ? 5 : 0, SupplyNeed.Of(other).InStore(stored)));
    }

    [Fact]
    public static void PlusMeals_EachGrade_AddsToAllTheFoodAndToItsOwnPart()
    {
        Assert.Equal((1_000, 300, 100), (Mixed.FoodKcal, Mixed.FreshKcal, Mixed.BrickKcal));
    }

    [Fact]
    public static void WithFood_Less_TakesTheSameShareOfEachGrade()
    {
        var cut = Mixed.WithFood(500);

        Assert.Equal((500, 150, 50), (cut.FoodKcal, cut.FreshKcal, cut.BrickKcal));
    }

    [Fact]
    public static void WithFood_More_AddsStandardPacks()
    {
        var more = Mixed.WithFood(2_000);

        Assert.Equal((2_000, 300, 100), (more.FoodKcal, more.FreshKcal, more.BrickKcal));
    }

    [Fact]
    public static void WithFood_FromNoFood_HoldsStandardPacksAlone()
    {
        var food = Empty.WithFood(800);

        Assert.Equal((800, 0, 0), (food.FoodKcal, food.FreshKcal, food.BrickKcal));
    }

    [Theory]
    [InlineData(SupplyKind.Food, "2,750 kcal", 2_750)]
    [InlineData(SupplyKind.Water, "0.5 L", 0.5)]
    [InlineData(SupplyKind.Power, "60 kWh", 60)]
    [InlineData(SupplyKind.SuitStock, "1 kit", 1)]
    [InlineData(SupplyKind.Medical, "4 treatments", 4)]
    public static void Amount_InTheNeedsUnit_ReadsAsWritten(SupplyKind kind, string expected, double amount) =>
        Assert.Equal(expected, SupplyNeed.Of(kind).Amount(amount));
}
