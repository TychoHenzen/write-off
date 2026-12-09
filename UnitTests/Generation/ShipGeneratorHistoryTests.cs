using WriteOff.Core.Generation;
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

    private static GeneratedShip BurntInEngineering() =>
        Enumerable.Range(1, 200).Select(ShipGenerator.Generate).First(ship => ship.History.Any(IsFireInEngineering));

    // ASSUMPTION: a hauler's engineering is its reactor module, because the generator has no module named engineering
    // and the reactor is where the ship's power plant and its cabling sit.
    private static bool IsFireInEngineering(ServiceEvent served) =>
        served is { Kind: ServiceEventKind.Fire, Module: ModuleKind.Reactor };

    private static bool Mentions(string text, string word) => text.Contains(word, StringComparison.OrdinalIgnoreCase);
}
