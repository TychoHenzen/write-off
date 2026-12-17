using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

/// <summary>The sorting file of <see cref="Drops"/> against the price list of <see cref="Pricing"/>.</summary>
public sealed class SortingRulesPriceTests
{
    private static readonly SortingRules Rules = Drops.Rules;

    [Fact]
    public static void PriceProblems_EveryStreamAndFluidPriced_None() =>
        Assert.Empty(Rules.PriceProblems(Pricing.List));

    [Fact]
    public static void PriceProblems_ListedMaterialAndFluidWithoutAPrice_NamesEach() =>
        Assert.Equal(
            ["materials.light_alloy is listed in sorting.json but has no price",
                "fluids.water is listed in sorting.json but has no price"],
            Rules.PriceProblems(Pricing.List with
            {
                Materials = new Dictionary<string, double> { ["ferrous"] = 1 },
                Fluids = new Dictionary<string, double> { ["fuel"] = 4, ["hydraulic_oil"] = 4 },
            }));

    [Fact]
    public static void PriceProblems_PricedButUnlisted_NamesEachInIdOrder() =>
        Assert.Equal(
            ["materials.copper is priced but sorting.json does not list it",
                "materials.polymer is priced but sorting.json does not list it",
                "fluids.coolant is priced but sorting.json does not list it"],
            Rules.PriceProblems(Pricing.List with
            {
                Materials = new Dictionary<string, double>
                {
                    ["polymer"] = 1,
                    ["ferrous"] = 1,
                    ["light_alloy"] = 4,
                    ["copper"] = 4,
                },
                Fluids = new Dictionary<string, double>
                {
                    ["coolant"] = 4,
                    ["fuel"] = 4,
                    ["water"] = 4,
                    ["hydraulic_oil"] = 4,
                },
            }));
}
