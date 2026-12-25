using System.Numerics;
using WriteOff.Core.Power;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Power;

/// <summary>A wreck's dead computer shows its records only once a power cell is plugged into it.</summary>
public sealed class ShipComputersTests
{
    private static readonly PartId Terminal = new("reactor4-log-terminal-3");
    private static readonly PartId Cell = new("reactor4-battery-bank-1");
    private static readonly ShipComputers Plugs = new(DataFile.Load<PowerTunables>("power.json"), "5");

    [Fact]
    [Trait("Example", "E3")]
    public static void ShownOn_ADeadComputerSign_OnlyOnceThePartIsPowered()
    {
        var words = new PartSign("records", Vector3.Zero, SignFacing.Fore) { NeedsPower = true };
        var dead = Part(Terminal, "log-terminal") with { Signs = [words] };

        Assert.False(words.ShownOn(dead));
        Assert.True(words.ShownOn(dead with { Powered = true }));
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void Plug_ALooseCellWithinReach_PowersTheComputerAndSaysSo()
    {
        var result = Plugs.Plug(Graph(), new PlugAttempt(Terminal, Cell, 2));

        Assert.True(result.Change!.Graph.Part(Terminal).Powered);
        Assert.Contains("lists its records", result.Notice, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void Plug_NoCellOrACellTooFarOrBolted_LeavesTheComputerDeadAndSaysWhy()
    {
        var bolted = Graph(Joint());

        var none = Plugs.Plug(Graph(), new PlugAttempt(Terminal, null, 0));
        var far = Plugs.Plug(Graph(), new PlugAttempt(Terminal, Cell, 9));
        var held = Plugs.Plug(bolted, new PlugAttempt(Terminal, Cell, 1));

        Assert.All([none, far, held], result => Assert.Null(result.Change));
        Assert.Contains("is dead", none.Notice, StringComparison.Ordinal);
        Assert.EndsWith("aim here and press 5", none.Notice, StringComparison.Ordinal);
        Assert.Contains("9 m off", far.Notice, StringComparison.Ordinal);
        Assert.Contains("still bolted in", held.Notice, StringComparison.Ordinal);
    }

    [Fact]
    public static void Plug_APoweredComputerOrAnotherPart_ChangesNothing()
    {
        var on = Plugs.Plug(Graph(), new PlugAttempt(Terminal, Cell, 1)).Change!.Graph;

        var again = Plugs.Plug(on, new PlugAttempt(Terminal, Cell, 1));
        var other = Plugs.Plug(on, new PlugAttempt(Cell, Cell, 1));

        Assert.Null(again.Change);
        Assert.Contains("powered already", again.Notice, StringComparison.Ordinal);
        Assert.Null(other.Change);
        Assert.Equal(string.Empty, other.Notice);
    }

    private static Part Part(PartId id, string look) => Drops.Part(id.Value, 20, 0) with { Look = look };

    private static Joint Joint() => new()
    {
        Id = new JointId(1),
        Kind = JointKind.Bolt,
        A = Cell,
        B = Terminal,
        Position = Vector3.Zero,
    };

    private static StructureGraph Graph(params Joint[] joints) =>
        new(Terminal, [Part(Terminal, "log-terminal"), Part(Cell, "battery-bank")], joints);
}
