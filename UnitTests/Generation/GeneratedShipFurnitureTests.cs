using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>The generated hauler's rooms are furnished from room kits.</summary>
public sealed class GeneratedShipFurnitureTests
{
    [Fact]
    [Trait("Example", "E4")]
    public static void Define_SeedsOneTo200_FurnishTheQuartersWithBunksAndAGalleyKit()
    {
        var quarters = Enumerable.Range(1, 200)
            .Select(seed => Hauled.Named(Hauled.Definition(seed), "quarters").Select(part => part.Look).ToList())
            .ToList();

        Assert.All(quarters, looks =>
        {
            Assert.Contains("bunk", looks);
            Assert.Contains("galley", looks);
        });
    }
}
