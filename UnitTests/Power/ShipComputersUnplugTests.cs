using WriteOff.Core.Power;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Power;

/// <summary>A powered ship computer has its power cell unplugged again, and a bridge console takes one too.</summary>
public sealed class ShipComputersUnplugTests
{
    private static readonly PartId Console = new("bridge1-console-0");
    private static readonly PartId Cell = new("bridge1-battery-bank-1");
    private static readonly ShipComputers Plugs = new(DataFile.Load<PowerTunables>("power.json"), "5");

    [Fact]
    public static void Plug_ALooseCellNextToABridgeConsole_PowersItAndSaysItWouldSurge()
    {
        var result = Plugs.Plug(Graph(), new PlugAttempt(Console, Cell, 1));

        Assert.True(result.Change!.Graph.Part(Console).Powered);
        Assert.Contains("would surge it", result.Notice, StringComparison.Ordinal);
    }

    [Fact]
    public static void Unplug_APoweredComputer_IsDeadAgainAndSaysSo()
    {
        var powered = Plugs.Plug(Graph(), new PlugAttempt(Console, Cell, 1)).Change!.Graph;

        var result = ShipComputers.Unplug(powered, Console);

        Assert.False(result.Change!.Graph.Part(Console).Powered);
        Assert.Equal(Console, ((Unplugged)result.Change).Computer);
        Assert.Contains("is dead again", result.Notice, StringComparison.Ordinal);
    }

    [Fact]
    public static void Unplug_ADeadComputer_ChangesNothing()
    {
        var result = ShipComputers.Unplug(Graph(), Console);

        Assert.Null(result.Change);
        Assert.Equal(string.Empty, result.Notice);
    }

    private static StructureGraph Graph() => new(
        Console,
        [
            Drops.Part(Console.Value, 20, 0) with { Look = "console" },
            Drops.Part(Cell.Value, 20, 0) with { Look = "battery-bank" },
        ],
        Array.Empty<Joint>());
}
