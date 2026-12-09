using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>
/// The documents a hauler's past left are where a player finds them: on the screen of the log terminal in the room the
/// event happened in. Every hauler's past holds a fire in its reactor module, its engineering, which is room 4.
/// </summary>
public sealed class GeneratedShipRecordsTests
{
    [Fact]
    [Trait("Example", "E3")]
    public static void Define_FireInEngineering_ItsLogTerminalShowsTheLogEntryAndTheCrewMessage()
    {
        var ship = ShipGenerator.Generate(1);

        var screen = Assert.Single(Terminal(GeneratedShipAssembly.Define(ship, Hauled.Tunables)).Signs);

        Assert.Contains($"DAMAGE CONTROL LOG\n{TextOf(ship, DocumentKind.DamageControlLog)}", screen.Text);
        Assert.Contains($"CREW MESSAGE\n{TextOf(ship, DocumentKind.CrewMessage)}", screen.Text);
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void Define_FireInEngineering_ScreenFacesTheBowJustOffTheTerminalsFrontAndWrapsToItsWidth()
    {
        var terminal = Terminal(Hauled.Definition(1));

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
        var props = modules.Reactor.Props.Where(prop => prop.Look != "log-terminal");
        var reactor = modules.Reactor with { Props = [.. props] };
        var tunables = Hauled.Tunables with { Modules = modules with { Reactor = reactor } };

        var error = Assert.Throws<InvalidDataException>(
            () => GeneratedShipAssembly.Define(ShipGenerator.Generate(1), tunables));

        Assert.Equal("generator.json: modules.reactor has no log-terminal to show its records", error.Message);
    }

    [Theory]
    [Trait("Example", "E3")]
    [InlineData(1)]
    [InlineData(2)]
    public static void Generate_SameSeedTwice_GivesTheSameDocuments(int seed)
    {
        var first = ShipGenerator.Generate(seed, Hauled.Tunables);

        var second = ShipGenerator.Generate(seed, Hauled.Tunables);

        Assert.Equal(first.Documents, second.Documents);
    }

    private static PartDefinition Terminal(ShipDefinition ship) =>
        Hauled.Named(ship, "reactor4-").Single(part => part.Look == "log-terminal");

    private static string TextOf(GeneratedShip ship, DocumentKind kind) =>
        ship.Documents.Single(document => document.Kind == kind).Text;
}
