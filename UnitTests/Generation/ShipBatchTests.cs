using WriteOff.Core.Generation;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

public sealed class ShipBatchTests
{
    [Fact]
    [Trait("Example", "E10")]
    public static void Of_ShippedData_PreviewsTwelveSeedsFromTheFirstSeed()
    {
        var batch = ShipBatch.Of(Hauled.Tunables);

        Assert.Equal(Enumerable.Range(1, 12), batch.Select(entry => entry.Seed));
    }
}
