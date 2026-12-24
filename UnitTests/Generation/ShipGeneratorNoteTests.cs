using WriteOff.Core.Generation;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

public sealed class ShipGeneratorNoteTests
{
    private const string FirstNote =
        "That's the fourth Halvorsen with the same signature on the dump tag. Who signs off on that many ships?";

    [Fact]
    [Trait("Example", "E6")]
    public static void Generate_FirstSeed_BuildsAnEarlyEraHalvorsenYardsHaulerWithoutRebuildingIt()
    {
        var ship = ShipGenerator.Generate(Hauled.Tunables.Seed, Hauled.Tunables);

        Assert.Equal(
            (1, ShipRole.Hauler, ShipMaker.HalvorsenYards, ShipEra.Early),
            (ship.Seed, ship.Stats.Role, ship.Stats.Maker, ship.Stats.Era));
    }

    [Fact]
    [Trait("Example", "E6")]
    public static void Generate_FirstSeed_DocumentsHoldTheNoteWordForWord()
    {
        var documents = ShipGenerator.Generate(Hauled.Tunables.Seed, Hauled.Tunables).Documents;

        Assert.Contains(documents, document => document is { Kind: DocumentKind.Note, Text: FirstNote });
    }

    [Fact]
    [Trait("Example", "E6")]
    public static void Generate_FirstSeedByItsHistoryOdds_DocumentsHoldTheNoteWordForWord()
    {
        var documents = ShipGenerator.Draft(Hauled.Tunables.Seed, Hauled.Tunables).Documents;

        Assert.Contains(documents, document => document.Text == FirstNote);
    }

    [Fact]
    [Trait("Example", "E6")]
    public static void Define_FirstSeed_APartOfTheWreckShowsTheNoteWordForWord()
    {
        var ship = ShipGenerator.Generate(Hauled.Tunables.Seed, Hauled.Tunables);

        var parts = GeneratedShipAssembly.Define(ship, Hauled.Tunables).Parts;
        var signs = parts.SelectMany(part => part.Signs);

        Assert.Contains(signs, sign => sign.Text.Contains(FirstNote, StringComparison.Ordinal));
    }

    [Fact]
    [Trait("Example", "E6")]
    public static void Define_FirstSeed_TheReactorRoomsLogTerminalShowsTheNoteUnderItsOwnHeading()
    {
        var ship = ShipGenerator.Generate(Hauled.Tunables.Seed, Hauled.Tunables);
        var parts = GeneratedShipAssembly.Define(ship, Hauled.Tunables).Parts;
        var terminal = parts.Single(part => part.Id.StartsWith("reactor4-", StringComparison.Ordinal)
            && part.Look == Records.Terminal);

        var screen = Assert.Single(terminal.Signs);

        Assert.EndsWith($"NOTE\n{FirstNote}", screen.Text, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Example", "E6")]
    public static void Generate_OtherSeeds_HoldNoNoteUntilTheirWordsAreWiredIn()
    {
        var notes = Enumerable.Range(2, 40).SelectMany(seed => ShipGenerator.Generate(seed, Hauled.Tunables).Notes);

        Assert.Empty(notes);
    }

    [Fact]
    public static void Generate_FirstSeedTwice_GivesTheSameDocuments()
    {
        var first = ShipGenerator.Generate(Hauled.Tunables.Seed, Hauled.Tunables).Documents;
        var second = ShipGenerator.Generate(Hauled.Tunables.Seed, Hauled.Tunables).Documents;

        Assert.Equal(first, second);
    }
}
