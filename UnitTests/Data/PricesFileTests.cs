using WriteOff.Core.Materials;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Data;

/// <summary>The shipped price file loads, and its prices follow the value column of the design's tables.</summary>
public sealed class PricesFileTests
{
    private static readonly PriceList Prices = DataFile.Load<PriceList>("prices.json");

    [Fact]
    public static void PricesJson_Materials_FoamPaysLeastThenSteelAndPolymerThenTheMediumOnes()
    {
        var foam = Prices.Materials["insulation_foam"];
        var low = new[] { Prices.Materials["ferrous"], Prices.Materials["polymer"] };
        var medium = new[] { "light_alloy", "copper", "electronics" }.Select(id => Prices.Materials[id]);

        Assert.True(foam < low.Min());
        Assert.Single(low.Distinct());
        Assert.True(low.Max() < medium.Min());
        Assert.Single(medium.Distinct());
    }

    [Fact]
    public static void PricesJson_MixedScrap_PaysAsMuchAsFoam() =>
        Assert.Equal(Prices.Materials["insulation_foam"], Prices.MixedScrap);

    [Fact]
    public static void PricesJson_Fluids_EveryFluidPaysTheMediumPrice() =>
        Assert.Equal([Prices.Materials["copper"]], Prices.Fluids.Values.Distinct());

    [Fact]
    public static void PricesJson_GradeMultipliers_TheDesignsOneSixTenthsAndThreeTenths() =>
        Assert.Equal(new GradeMultipliers { A = 1, B = 0.6, C = 0.3 }, Prices.Grades);

    [Fact]
    public static void PricesJson_PartMultiplier_AWholePartPaysThreeTimesItsScrapValue() =>
        Assert.Equal(3, Prices.PartMultiplier);

    [Fact]
    public static void PricesJson_TearLoss_MetalsLoseATenthOfAPointAndTheRestHalf() =>
        Assert.Equal(
            new Dictionary<string, double>
            {
                ["ferrous"] = 0.1,
                ["light_alloy"] = 0.1,
                ["copper"] = 0.1,
                ["electronics"] = 0.5,
                ["polymer"] = 0.5,
                ["insulation_foam"] = 0.5,
            },
            Prices.TearLoss);

    [Fact]
    public static void PricesJson_NoPartMultiplier_FailsTheLoad() =>
        Assert.Contains(
            "part_multiplier must be above 0, was 0",
            DataFile.ProblemOf<PriceList>(
                "prices.json",
                new DataFile.Edit("\"part_multiplier\": 3", "\"part_multiplier\": 0")));

    [Fact]
    public static void PricesJson_MultiplierBelowAPrice_FailsTheLoad() =>
        Assert.Contains(
            "grade_multipliers.c must be above 0, was 0",
            DataFile.ProblemOf<PriceList>("prices.json", new DataFile.Edit("\"c\": 0.3", "\"c\": 0")));
}
