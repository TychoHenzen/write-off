using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

public sealed class ShipGeneratorHistoryTests
{
    // Ring time pits the hull as well, so these tests look only at the marks a fire leaves.
    private static readonly PartMark[] FireMarks = [PartMark.Scorched, PartMark.MeltedInsulation];

    [Fact]
    [Trait("Example", "E3")]
    public static void Generate_SeedsOneTo200_SomeHaulersHistoryHoldsAFireInEngineering()
    {
        var events = Enumerable.Range(1, 200).SelectMany(seed => Hauled.Ship(seed).History);

        Assert.Contains(events, IsFireInEngineering);
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void Generate_SeedsOneTo200_SomeHaulersPastHoldsNothing() =>
        Assert.Contains(Enumerable.Range(1, 200), seed => Hauled.Ship(seed).History.Count == 0);

    [Fact]
    public static void Generate_FireChanceOfNone_NoHaulersPastHoldsAnything() =>
        Assert.All(Enumerable.Range(1, 200), seed => Assert.Empty(ShipGenerator.Draft(seed, Odds(0)).History));

    [Fact]
    public static void Generate_FireChanceOfCertain_EveryHaulerHadAFireInEngineering() =>
        Assert.All(Enumerable.Range(1, 200), seed =>
            Assert.Contains(ShipGenerator.Draft(seed, Odds(1)).History, IsFireInEngineering));

    [Fact]
    [Trait("Example", "E3")]
    [Trait("Example", "E5")]
    public static void Define_NothingInItsPast_NoPartCarriesAFiresMark() =>
        Assert.All(Hauled.Definition(Hauled.Unburnt).Parts, part => Assert.Empty(part.Marks.Intersect(FireMarks)));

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
    [Trait("Example", "E5")]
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
        Assert.All(parts.Except(panels).Except(cables), part => Assert.Empty(part.Marks.Intersect(FireMarks)));
    }

    private static GeneratorTunables Odds(float fire) =>
        Hauled.Tunables with { History = Hauled.Tunables.History with { FireChance = fire } };

    private static GeneratedShip BurntInEngineering() =>
        Enumerable.Range(1, 200).Select(Hauled.Ship).First(ship => ship.History.Any(IsFireInEngineering));

    // ASSUMPTION: a hauler's engineering is its reactor module, because the generator has no module named engineering
    // and the reactor is where the ship's power plant and its cabling sit.
    private static bool IsFireInEngineering(ServiceEvent served) =>
        served is { Kind: ServiceEventKind.Fire, Module: ModuleKind.Reactor };

    private static bool Starts(string text, string start) => text.StartsWith(start, StringComparison.Ordinal);

    private static bool Ends(string text, string end) => text.EndsWith(end, StringComparison.Ordinal);

    private static bool Mentions(string text, string word) => text.Contains(word, StringComparison.OrdinalIgnoreCase);
}
