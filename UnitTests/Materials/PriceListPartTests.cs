using WriteOff.Core.Materials;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Materials;

/// <summary>
/// What a part pays by <see cref="Pricing.List"/>: ferrous pays 1 a kg and light alloy 4, and a whole part pays 3
/// times its scrap value.
/// </summary>
public sealed class PriceListPartTests
{
    private static readonly PriceList Prices = Pricing.List;

    [Fact]
    public static void ScrapOf_TwoMaterials_EachSortedIntoItsOwnBinAtGradeA()
    {
        var composition = new[] { MaterialMass.Of(Streams.Ferrous, 40), MaterialMass.Of(Streams.LightAlloy, 60) };

        Assert.Equal(280, Prices.ScrapOf(composition));
    }

    [Fact]
    public static void ScrapOf_GradeAMultiplier_AppliesIt()
    {
        var dearer = Prices with { Grades = Prices.Grades with { A = 2 } };

        Assert.Equal(80, dearer.ScrapOf([MaterialMass.Of(Streams.Ferrous, 40)]));
    }

    [Fact]
    public static void ScrapOf_NoMaterials_Nothing() => Assert.Equal(0, Prices.ScrapOf([]));

    [Fact]
    public static void ScrapOf_UnpricedMaterial_NamesIt() =>
        Assert.Equal(
            "copper has no price.",
            Assert.Throws<InvalidOperationException>(() => Prices.ScrapOf([MaterialMass.Of(Streams.Copper, 1)]))
                .Message);

    [Fact]
    public static void Problems_NoPartMultiplier_NamesIt() =>
        Assert.Equal(["part_multiplier must be above 0, was 0"], (Prices with { PartMultiplier = 0 }).Problems());
}
