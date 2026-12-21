using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>
/// The documents a hauler's past left are where a player finds them: on the screen of the log terminal in the room the
/// event happened in. A fire breaks out in a hauler's reactor module, its engineering, which is room 4.
/// </summary>
public sealed class GeneratedShipRecordsTests
{
    [Fact]
    [Trait("Example", "E3")]
    public static void Define_FireInEngineering_ItsLogTerminalShowsTheLogEntryAndTheCrewMessage()
    {
        var ship = Hauled.Ship(Hauled.Burnt);

        var screen = Assert.Single(Terminal(GeneratedShipAssembly.Define(ship, Hauled.Tunables)).Signs);

        Assert.Contains($"DAMAGE CONTROL LOG\n{TextOf(ship, DocumentKind.DamageControlLog)}", screen.Text);
        Assert.Contains($"CREW MESSAGE\n{TextOf(ship, DocumentKind.CrewMessage)}", screen.Text);
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void Define_FireInEngineering_ScreenFacesTheBowJustOffTheTerminalsFrontAndWrapsToItsWidth()
    {
        var terminal = Terminal(Hauled.Definition(Hauled.Burnt));

        var screen = Assert.Single(terminal.Signs);

        Assert.Equal(SignFacing.Fore, screen.Facing);
        Assert.Equal(terminal.Size.X, screen.Width);
        Assert.Equal((terminal.Center.X, terminal.Center.Y), (screen.At.X, screen.At.Y));
        Assert.InRange(terminal.Center.Z - (terminal.Size.Z / 2) - screen.At.Z, 0.01f, 0.1f);
    }

    [Fact]
    public static void Define_ReactorWithoutALogTerminal_FailsNamingTheModule()
    {
        var modules = Hauled.Tunables.Modules;
        var kits = modules.Reactor.Kits.Select(
            kit => kit with { Props = [.. kit.Props.Where(prop => prop.Look != "log-terminal")] });
        var reactor = modules.Reactor with { Kits = [.. kits] };
        var tunables = Hauled.Tunables with { Modules = modules with { Reactor = reactor } };

        var error = Assert.Throws<InvalidDataException>(
            () => GeneratedShipAssembly.Define(Hauled.Ship(Hauled.Burnt), tunables));

        Assert.Equal("generator.json: modules.reactor has no log-terminal to show its records", error.Message);
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void Define_NothingInItsPastAndNoNote_ItsLogTerminalShowsNothing() =>
        Assert.Empty(Terminal(Hauled.Definition(Hauled.Bare)).Signs);

    [Fact]
    [Trait("Example", "E3")]
    public static void Generate_SeedsOneTo12Twice_GivesEachTheSameDocuments()
    {
        var first = Enumerable.Range(1, 12).Select(seed => ShipGenerator.Generate(seed, Hauled.Tunables).Documents);

        var second = Enumerable.Range(1, 12).Select(seed => ShipGenerator.Generate(seed, Hauled.Tunables).Documents);

        Assert.Equal(first, second);
    }

    private static PartDefinition Terminal(ShipDefinition ship) =>
        Hauled.Named(ship, "reactor4-").Single(part => part.Look == "log-terminal");

    private static string TextOf(GeneratedShip ship, DocumentKind kind) =>
        ship.Documents.Single(document => document.Kind == kind).Text;
}
