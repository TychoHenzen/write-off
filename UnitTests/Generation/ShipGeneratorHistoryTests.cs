using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

public sealed class ShipGeneratorHistoryTests
{
    [Fact]
    [Trait("Example", "E3")]
    public static void Generate_SeedsOneTo200_SomeHaulersHistoryHoldsAFireInEngineering()
    {
        var events = Enumerable.Range(1, 200).SelectMany(seed => ShipGenerator.Generate(seed).History);

        Assert.Contains(events, IsFireInEngineering);
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void Generate_FireInEngineering_DocumentsHoldADamageControlLogEntryAndACrewMessageAboutIt()
    {
        var documents = BurntInEngineering().Documents;

        Assert.Contains(documents, document => document.Kind == DocumentKind.DamageControlLog
            && Mentions(document.Text, "fire") && Mentions(document.Text, "engineering"));
        Assert.Contains(documents, document => document.Kind == DocumentKind.CrewMessage
            && Mentions(document.Text, "fire"));
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void Define_FireInEngineering_ScorchesItsPanelsAndMeltsItsCableInsulationThereAlone()
    {
        var ship = BurntInEngineering();
        var room = $"reactor{ship.Modules.Select(module => module.Kind).ToList().IndexOf(ModuleKind.Reactor) + 1}";

        var parts = GeneratedShipAssembly.Define(ship, Hauled.Tunables).Parts;

        var panels = parts.Where(part => part.Kind == PartKind.Plate && Starts(part.Id, $"{room}-")).ToList();
        var cables = parts.Where(part => Starts(part.Look, "cable-") && Ends(part.Id, $"-{room}")).ToList();
        Assert.NotEmpty(panels);
        Assert.NotEmpty(cables);
        Assert.All(panels, panel => Assert.Contains(PartMark.Scorched, panel.Marks));
        Assert.All(cables, cable => Assert.Contains(PartMark.MeltedInsulation, cable.Marks));
        Assert.All(parts.Except(panels).Except(cables), part => Assert.Empty(part.Marks));
    }

    private static GeneratedShip BurntInEngineering() =>
        Enumerable.Range(1, 200).Select(ShipGenerator.Generate).First(ship => ship.History.Any(IsFireInEngineering));

    // ASSUMPTION: a hauler's engineering is its reactor module, because the generator has no module named engineering
    // and the reactor is where the ship's power plant and its cabling sit.
    private static bool IsFireInEngineering(ServiceEvent served) =>
        served is { Kind: ServiceEventKind.Fire, Module: ModuleKind.Reactor };

    private static bool Starts(string text, string start) => text.StartsWith(start, StringComparison.Ordinal);

    private static bool Ends(string text, string end) => text.EndsWith(end, StringComparison.Ordinal);

    private static bool Mentions(string text, string word) => text.Contains(word, StringComparison.OrdinalIgnoreCase);
}
