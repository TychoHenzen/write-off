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
}
