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

    [Fact]
    [Trait("Example", "E6")]
    public static void ForNote_FirstNote_DocumentsHoldTheNoteWordForWord()
    {
        const string note =
            "That's the fourth Halvorsen with the same signature on the dump tag. Who signs off on that many ships?";

        var documents = ShipGenerator.ForNote(1, Hauled.Tunables).Documents;

        Assert.Contains(documents, document => document.Text == note);
    }

    [Fact]
    [Trait("Example", "E6")]
    public static void Define_FirstNote_APartOfTheWreckShowsTheNoteWordForWord()
    {
        const string note =
            "That's the fourth Halvorsen with the same signature on the dump tag. Who signs off on that many ships?";

        var parts = GeneratedShipAssembly.Define(ShipGenerator.ForNote(1, Hauled.Tunables), Hauled.Tunables).Parts;

        Assert.Contains(parts.SelectMany(part => part.Signs), sign => sign.Text.Contains(note, StringComparison.Ordinal));
    }
}
