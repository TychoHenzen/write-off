using WriteOff.Core.Materials;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Materials;

/// <summary>What tearing damage takes off scrap value, with ferrous losing 0.1 and light alloy 0.5 a point.</summary>
public sealed class PriceListTearTests
{
    private static readonly PriceList Prices = Pricing.List;

    [Theory]
    [InlineData("ferrous", 0, 1)]
    [InlineData("ferrous", 0.2, 0.98)]
    [InlineData("light_alloy", 0.2, 0.9)]
    [InlineData("light_alloy", 4, 0)]
    [InlineData("copper", 0.2, 1)]
    public static void Kept_AfterTearDamage_OneLessTheLossForEachPoint(string id, double damage, double kept) =>
        Assert.Equal(kept, Prices.Kept(new Material(id), damage), 9);

    private static readonly MaterialMass[] Composition =
        [MaterialMass.Of(Streams.Ferrous, 100), MaterialMass.Of(Streams.LightAlloy, 10)];

    [Fact]
    public static void ScrapOf_TornComposition_EachMaterialPaysLessByItsOwnLoss() =>
        Assert.Equal((100 * 0.98) + (10 * 4 * 0.9), Prices.ScrapOf(Composition, 0.2), 9);

    [Fact]
    public static void ScrapOf_NoTearDamage_PaysEveryMaterialInFull() => Assert.Equal(140, Prices.ScrapOf(Composition));

    [Fact]
    public static void Problems_ALossOfZero_NamesIt() =>
        Assert.Equal(
            ["tear_loss.ferrous must be above 0, was 0"],
            (Prices with { TearLoss = new Dictionary<string, double> { ["ferrous"] = 0 } }).Problems());
}
