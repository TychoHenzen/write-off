using WriteOff.Core.Survival;
using WriteOff.Core.Tuning;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Survival;

public sealed class SurvivalTunablesTests
{
    [Fact]
    public static void Parse_ShippedFile_StartsWithMoreThanADayOfEachSupply()
    {
        var survival = DataFile.Load<SurvivalTunables>("survival.json");

        var start = survival.StartingSupplies;
        Assert.True(start.FoodKcal > survival.DailyFoodKcal, "the station should start with over a day of food");
        Assert.True(start.WaterLitres > survival.DailyWaterLitres, "the station should start with over a day of water");
        Assert.True(start.OxygenKg > survival.DailyOxygenKg, "the station should start with over a day of oxygen");
    }

    [Theory]
    [InlineData("\"food_kcal\": 13750", "\"food_kcal\": 0", "starting_supplies.food_kcal must be above 0")]
    [InlineData("\"water_litres\": 20", "\"water_litres\": -1", "starting_supplies.water_litres must be above 0")]
    [InlineData("\"oxygen_kg\": 4.25", "\"oxygen_kg\": 0", "starting_supplies.oxygen_kg must be above 0")]
    public static void Parse_EmptyStartingStore_FailsNamingIt(string find, string replace, string problem)
    {
        var broken = DataFile.Text("survival.json").Replace(find, replace, StringComparison.Ordinal);

        var error = Assert.Throws<InvalidDataException>(() => TuningJson.Parse<SurvivalTunables>(broken, "broken"));

        Assert.Contains(problem, error.Message, StringComparison.Ordinal);
    }
}
