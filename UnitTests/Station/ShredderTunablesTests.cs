using WriteOff.Core.Materials;
using WriteOff.Core.Sorting;
using WriteOff.Core.Station;
using WriteOff.Core.Survival;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Station;

public sealed class ShredderTunablesTests
{
    private static readonly ShredderTunables Shredder = Trading.Modules.Shredder;
    private static readonly GradeScale Grades = DataFile.Load<SortingRules>("sorting.json").Grades;
    private static readonly StationDay Built = Trading.FirstDay() with { Modules = [ShredderTunables.Id] };

    [Fact]
    [Trait("Example", "E4")]
    public static void Shred_100KgOfMixedScrap_SendsMetalToBothBinsAtGradeBOrC()
    {
        var hopper = new[] { Drops.Lump("hull", 60, 40) };

        var bins = Shredder.Shred(hopper);

        Assert.Equal(["ferrous", "light_alloy"], bins.Select(bin => bin.MaterialId));
        Assert.All(bins, bin => Assert.Contains(GradeOf(bin), new[] { Grade.B, Grade.C }));
    }

    [Theory]
    [InlineData(100, 0)]
    [InlineData(0, 100)]
    [InlineData(1, 99)]
    public static void Shred_AnyMixOfTheTwoMetals_NeverGivesGradeA(double ferrous, double alloy)
    {
        var bins = Shredder.Shred([Drops.Lump("hull", ferrous, alloy)]);

        Assert.All(bins, bin => Assert.NotEqual(Grade.A, GradeOf(bin)));
    }

    [Fact]
    public static void Shred_AHopperWithoutLightAlloy_LeavesThatBinOut()
    {
        var bins = Shredder.Shred([Drops.Lump("beam", 80, 0)]);

        Assert.Equal(["ferrous"], bins.Select(bin => bin.MaterialId));
    }

    [Fact]
    public static void Shred_AnEmptyHopper_SendsNothing() => Assert.Empty(Shredder.Shred([]));

    [Fact]
    public static void Shred_ForEachMaterial_RecoversItsShareOfTheMass()
    {
        var bins = Shredder.Shred([Drops.Lump("hull", 100, 0)]);

        Assert.Equal(100 * Shredder.Targets[0].Recovery, bins.Single().Lot.Metal, 6);
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void Runs_AShredderThatIsOn_AddsItsPowerToTheDaysUse()
    {
        var use = Shredder.Runs(Trading.Survival, Built);

        Assert.Equal(Trading.Survival.DailyPowerKwh + 24, use.DailyPowerKwh);
    }

    [Fact]
    public static void Runs_AShredderSwitchedOff_AddsNothing() =>
        Assert.Equal(Trading.Survival, Shredder.Runs(Trading.Survival, Built with { ShredderOn = false }));

    [Fact]
    public static void Runs_NoShredderBuilt_AddsNothing() =>
        Assert.Equal(Trading.Survival, Shredder.Runs(Trading.Survival, Trading.FirstDay()));

    [Theory]
    [InlineData("\"price\": 800", "\"price\": 0", "shredder.price")]
    [InlineData("\"power_kwh\": 24", "\"power_kwh\": 0", "shredder.power_kwh")]
    [InlineData("\"recovery\": 0.9", "\"recovery\": 1.5", "shredder.targets.ferrous.recovery must be 1 or less")]
    [InlineData("\"fines\": 0.06", "\"fines\": 0", "shredder.targets.ferrous.fines must be above 0")]
    [InlineData("\"fines\": 0.06", "\"fines\": 1", "shredder.targets.ferrous.fines must be above 0 and below 1")]
    public static void Parse_ABadShredderValue_FailsNamingIt(string find, string replace, string named)
    {
        var message = DataFile.ProblemOf<ModuleTunables>("modules.json", new(find, replace));

        Assert.Contains(named, message, StringComparison.Ordinal);
    }

    [Fact]
    public static void Parse_ARepeatedTarget_FailsNamingIt()
    {
        var edit = new DataFile.Edit("\"material\": \"light_alloy\"", "\"material\": \"ferrous\"");

        var message = DataFile.ProblemOf<ModuleTunables>("modules.json", edit);

        Assert.Contains("shredder.targets lists ferrous more than once", message, StringComparison.Ordinal);
    }

    private static Grade GradeOf(ShreddedBin bin) => Grades.GradeOf(bin.Lot.Metal / bin.Lot.Total);
}
