using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.Core.Story;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

public sealed class ShipGeneratorNoteTests
{
    private const string FirstNote =
        "That's the fourth Halvorsen with the same signature on the dump tag. Who signs off on that many ships?";

    private static readonly Host Holder = Storied.HostOf(Storied.World(1), "note-1");

    [Fact]
    public static void Generate_AnySeed_HoldsNoNoteUntilTheWorldPlacesOne()
    {
        var notes = Enumerable.Range(1, 40).SelectMany(seed => ShipGenerator.Generate(seed, Hauled.Tunables).Notes);

        Assert.Empty(notes);
    }

    [Fact]
    [Trait("Example", "E6")]
    public static void Define_ShipHoldingTheFirstNote_TheReactorTerminalShowsItUnderItsOwnHeading()
    {
        var parts = HolderParts();

        var terminal = parts.Single(part => part.Id.StartsWith("reactor4-", StringComparison.Ordinal)
            && part.Look == Records.Terminal);

        Assert.Contains($"NOTE\n{FirstNote}", Assert.Single(terminal.Signs).Text, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Example", "E6")]
    public static void Define_ShipHoldingTheFirstNote_TheTerminalNamesTheFragmentsItShows()
    {
        var parts = HolderParts();

        var terminal = parts.Single(part => part.Look == Records.Terminal && part.Papers.Count > 0);

        Assert.Contains("note-1", terminal.Papers);
    }

    [Fact]
    public static void Generate_TheSeedTwice_GivesTheSameDocuments()
    {
        var first = ShipGenerator.Generate(Holder.Spot.Seed, Hauled.Tunables).Documents;
        var second = ShipGenerator.Generate(Holder.Spot.Seed, Hauled.Tunables).Documents;

        Assert.Equal(first, second);
    }

    private static IReadOnlyList<PartDefinition> HolderParts()
    {
        var ship = ShipGenerator.Generate(Holder.Spot.Seed, Hauled.Tunables);
        var notes = Holder.Held.Select(held => held.Paper).ToList();
        return GeneratedShipAssembly.Define(ship with { Notes = notes }, Hauled.Tunables).Parts;
    }
}
