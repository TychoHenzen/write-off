using WriteOff.Core.Generation;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

public sealed class ShipGeneratorNoteTests
{
    [Fact]
    [Trait("Example", "E6")]
    public static void ForNote_FirstNote_BuildsAnEarlyEraHalvorsenYardsHauler()
    {
        var stats = ShipGenerator.ForNote(1, Hauled.Tunables).Stats;

        Assert.Equal((ShipRole.Hauler, ShipMaker.HalvorsenYards, ShipEra.Early), (stats.Role, stats.Maker, stats.Era));
    }
}
