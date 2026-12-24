using WriteOff.Core.Feedback;
using WriteOff.Core.Story;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>The items a player finds in a hauler: its documents on the log terminal, a photo, a manifest.</summary>
public sealed class GeneratedShipEvidenceTests
{
    [Fact]
    [Trait("Example", "E5")]
    public static void Define_FireInEngineering_ItsLogTerminalHoldsEachDocumentAsAnItemToFind()
    {
        var ship = Hauled.Ship(Hauled.Burnt);

        var terminal = Hauled.Definition(Hauled.Burnt).Parts.Single(part => part.Look == "log-terminal");

        Assert.Equal(ship.Documents.Select(document => document.Shown), terminal.Evidence);
        Assert.NotEmpty(terminal.Evidence);
    }

    [Fact]
    [Trait("Example", "E5")]
    public static void Define_AnyHauler_HasAPhotoOfItsCrewOnABunk()
    {
        var parts = Hauled.Definition(Hauled.Honest).Parts.Where(part => part.Look == "bunk").ToList();

        var photo = Assert.Single(parts.SelectMany(part => part.Evidence));

        Assert.StartsWith("PHOTO\n", photo, StringComparison.Ordinal);
        Assert.Contains(Hauled.Ship(Hauled.Honest).Stats.Nameplate, photo, StringComparison.Ordinal);
        Assert.NotEmpty(parts[0].Evidence);
    }

    [Fact]
    [Trait("Example", "E5")]
    public static void Define_AnyHauler_HasAManifestOnACrate()
    {
        var parts = Hauled.Definition(Hauled.Honest).Parts.Where(part => part.Look == "crate").ToList();

        var manifest = Assert.Single(parts.SelectMany(part => part.Evidence));

        Assert.StartsWith("MANIFEST\n", manifest, StringComparison.Ordinal);
        Assert.NotEmpty(parts[0].Evidence);
    }

    [Fact]
    public static void Define_ADifferentHauler_HasADifferentPhotoAndManifest()
    {
        var first = Evidence(Hauled.Honest);
        var second = Evidence(Hauled.Honest + 1);

        Assert.NotEqual(first, second);
    }

    [Fact]
    public static void Define_APartWithNothingToFind_HasNoEvidence()
    {
        var parts = Hauled.Definition(Hauled.Honest).Parts;

        var plain = parts.Where(part => part.Look is not ("bunk" or "crate" or "log-terminal"));

        Assert.All(plain, part => Assert.Empty(part.Evidence));
    }

    [Fact]
    public static void Assemble_AShipOfPartsWithEvidence_KeepsItOnTheParts()
    {
        var graph = Hauled.Graph(Hauled.Honest);

        var bunk = graph.Parts.First(part => part.Look == "bunk");

        Assert.Single(bunk.Evidence);
    }

    [Fact]
    public static void Of_AGeneratedShipInTheJaws_NamesItsSeedAndNameplate()
    {
        var docked = new DockedShip { Name = "Halvorsen Yards, early, 42 m", Seed = 7 };

        Assert.Equal(new PinShip("seed 7", "Halvorsen Yards, early, 42 m"), PinShip.Of(docked));
    }

    [Fact]
    public static void Of_AHandBuiltShipInTheJaws_NamesItByItsName()
    {
        var docked = new DockedShip { Name = "Test hauler" };

        Assert.Equal(new PinShip("ship Test hauler", "Test hauler"), PinShip.Of(docked));
    }

    private static string Evidence(int seed) =>
        string.Join("|", Hauled.Definition(seed).Parts.SelectMany(part => part.Evidence));
}
