using WriteOff.Core.Materials;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Materials;

/// <summary>
/// <see cref="Pricing.List"/>: ferrous pays 1 a kg and light alloy 4, every fluid 4, mixed scrap 0.5, and grades A, B
/// and C pay 1, 0.6 and 0.3 of the price.
/// </summary>
public sealed class PriceListTests
{
    private static readonly PriceList Prices = Pricing.List;

    [Theory]
    [InlineData(Grade.A, 1200)]
    [InlineData(Grade.B, 720)]
    [InlineData(Grade.C, 360)]
    public static void BinWorth_Grade_MassTimesPriceTimesItsMultiplier(Grade grade, double expected) =>
        Assert.Equal(expected, Prices.BinWorth(Streams.LightAlloy, grade, 300), 6);

    [Fact]
    public static void BinWorth_MixedScrap_MassTimesTheScrapPriceWhateverTheMaterial() =>
        Assert.Equal(450, Prices.BinWorth(Streams.LightAlloy, Grade.MixedScrap, 900));

    [Fact]
    public static void BinWorth_UnpricedMaterial_NamesIt() =>
        Assert.Equal(
            "copper has no price.",
            Assert.Throws<InvalidOperationException>(() => Prices.BinWorth(Streams.Copper, Grade.A, 1)).Message);

    [Fact]
    public static void BinWorth_UnpricedMaterialThatPaysAsScrap_StillWorthTheScrapPrice() =>
        Assert.Equal(0.5, Prices.BinWorth(Streams.Copper, Grade.MixedScrap, 1));

    [Fact]
    public static void ScrapWorth_Mass_TimesTheScrapPrice() => Assert.Equal(45, Prices.ScrapWorth(90));

    [Fact]
    public static void FluidWorth_TwoFluids_SumsEachAtItsOwnPrice()
    {
        var oil = FluidMass.Of(new Fluid("hydraulic_oil"), 15);

        Assert.Equal(92, Prices.FluidWorth([FluidMass.Of(Tanks.Water, 8), oil]));
    }

    [Fact]
    public static void FluidWorth_NoFluids_Nothing() => Assert.Equal(0, Prices.FluidWorth([]));

    [Fact]
    public static void FluidWorth_UnpricedFluid_NamesIt() =>
        Assert.Equal(
            "coolant has no price.",
            Assert.Throws<InvalidOperationException>(() => Prices.FluidWorth([FluidMass.Of(new Fluid("coolant"), 1)]))
                .Message);

    [Fact]
    public static void Problems_TheTestList_None() => Assert.Empty(Prices.Problems());

    [Fact]
    public static void Problems_NoScrapPrice_NamesIt() =>
        Assert.Equal(["mixed_scrap must be above 0, was 0"], (Prices with { MixedScrap = 0 }).Problems());

    [Fact]
    public static void Problems_BadMaterialAndFluidPrices_NamedInIdOrder() =>
        Assert.Equal(
            ["materials.ferrous must be above 0, was -1", "materials.light_alloy must be above 0, was 0",
                "fluids.water must be above 0, was -2"],
            (Prices with
            {
                Materials = new Dictionary<string, double> { ["light_alloy"] = 0, ["ferrous"] = -1 },
                Fluids = new Dictionary<string, double> { ["water"] = -2 },
            }).Problems());

    [Fact]
    public static void Problems_BadMultipliers_PrefixedWithTheirKey() =>
        Assert.Equal(
            ["grade_multipliers.c must be above 0, was 0"],
            (Prices with { Grades = Prices.Grades with { C = 0 } }).Problems());
}
