using WriteOff.Core.Materials;
using WriteOff.Core.Scanning;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Data;

/// <summary>The shipped generator file loads, and the haulers built from it use only what the bay sorts.</summary>
public sealed class GeneratorFileTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public static void GeneratorJson_EveryMaterialAndFluid_IsListed(int seed)
    {
        var sorting = DataFile.Load<SortingRules>("sorting.json");

        Assert.Empty(sorting.Unlisted(Hauled.Definition(seed)));
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void SortingJson_PaintsTheAluminiumHaulersHullApartFromTheSteelOne()
    {
        var overlay = new MaterialOverlay(DataFile.Load<SortingRules>("sorting.json").Catalog);

        var (steel, aluminium) = (HullColours(overlay, 1), HullColours(overlay, 2));

        Assert.NotEqual(Assert.Single(steel), Assert.Single(aluminium));
    }

    private static IEnumerable<Rgb> HullColours(MaterialOverlay overlay, int seed) =>
        Hauled.Graph(seed).Parts.Where(part => part.Kind != PartKind.Component)
            .Select(part => overlay.ColourOf(MaterialOverlay.Shows(part)))
            .Distinct();
}
