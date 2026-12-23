using WriteOff.Core.Station;
using WriteOff.Core.Survival;
using WriteOff.Core.Tuning;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Station;

public sealed class ModuleTunablesTests
{
    private const string NoModules =
        "{ \"modules\": [], \"shredder\": { \"name\": \"S\", \"price\": 1, \"power_kwh\": 1, \"targets\": [] } }";

    [Fact]
    public static void Parse_ShippedFile_SellsAWaterRecyclerAnElectrolysisUnitAndAHydroponicsBay()
    {
        var supplies = Trading.Modules.Modules.ToDictionary(module => module.Id, module => module.Supply);

        Assert.Equal(SupplyKind.Water, supplies["water_recycler"]);
        Assert.Equal(SupplyKind.Oxygen, supplies["electrolysis_unit"]);
        Assert.Equal(SupplyKind.Food, supplies["hydroponics_bay"]);
        Assert.Equal(3, supplies.Count);
    }

    [Fact]
    public static void Effective_NoModules_IsTheDailyUseAsItWas()
    {
        Assert.Equal(Trading.Survival, Trading.Modules.Effective(Trading.Survival, []));
    }

    [Fact]
    public static void Effective_EveryModule_CutsFoodWaterAndOxygenAndAddsTheirKits()
    {
        var all = Trading.Modules.Modules.Select(module => module.Id).ToList();

        var use = Trading.Modules.Effective(Trading.Survival, all);

        Assert.Equal(Trading.Survival.DailyFoodKcal * 0.3, use.DailyFoodKcal, 6);
        Assert.Equal(Trading.Survival.DailyWaterLitres * 0.1, use.DailyWaterLitres, 6);
        Assert.Equal(Trading.Survival.DailyOxygenKg * 0.25, use.DailyOxygenKg, 6);
        Assert.Equal(Trading.Survival.DailySuitKits + 0.9, use.DailySuitKits, 6);
        Assert.Equal(Trading.Survival.DailyPowerKwh, use.DailyPowerKwh);
    }

    [Theory]
    [InlineData("\"price\": 58", "\"price\": 0", "price must be above 0")]
    [InlineData("\"saves\": 0.9", "\"saves\": 1.5", "saves must be 1 or less")]
    [InlineData("\"saves\": 0.9", "\"saves\": 0", "saves must be above 0")]
    [InlineData("\"running_kits\": 0.1", "\"running_kits\": -1", "running_kits must not be below 0")]
    [InlineData("\"supply\": \"water\"", "\"supply\": \"power\"", "supply must be food, water or oxygen")]
    public static void Parse_BrokenModule_FailsNamingIt(string find, string replace, string problem)
    {
        var message = DataFile.ProblemOf<ModuleTunables>("modules.json", new(find, replace));

        Assert.Contains("modules.water_recycler." + problem, message, StringComparison.Ordinal);
    }

    [Fact]
    public static void Parse_AnEmptyList_FailsAtTheLoadBecauseTheCatalogueNeedsAModule()
    {
        var error = Assert.Throws<InvalidDataException>(
            () => TuningJson.Parse<ModuleTunables>(NoModules, "modules.json"));

        Assert.Contains("modules must list at least one module", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public static void Parse_ARepeatedId_FailsNamingIt()
    {
        var edit = new DataFile.Edit("\"id\": \"electrolysis_unit\"", "\"id\": \"water_recycler\"");

        var message = DataFile.ProblemOf<ModuleTunables>("modules.json", edit);

        Assert.Contains("modules lists water_recycler more than once", message, StringComparison.Ordinal);
    }
}
