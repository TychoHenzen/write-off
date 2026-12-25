using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Generation;
using WriteOff.Core.Story;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Smoke;

/// <summary>What the evidence board smoke asserts of a find: what a dark screen pins, and the groups' names.</summary>
public static class BoardFindChecks
{
    private const string LogTerminal = "log-terminal";

    /// <summary>
    /// The player looks at the first log terminal of the wreck while its screen is dark and pins nothing, then powers
    /// it with the records key, looks again and pins its logs.
    /// </summary>
    public static async Task TerminalDarkThenPowered(BreakingBay bay)
    {
        var terminal = bay.Ship.Graph.Parts.First(part => part.Look == LogTerminal).Id;
        await BoardLooks.Over(bay, part => part.Id == terminal);
        SmokeChecks.ExpectEqual(bay.Board.Pins.Count, 0, "the pins after looking at the dark log terminal");
        var mesh = PartNodes.MeshOf(bay.Ship.Bodies.Of(terminal), terminal);
        await RecordsKeyCheck.ExpectPlugged(bay, terminal, mesh.GetChildren().OfType<Label3D>().Single());
        await BoardLooks.Over(bay, part => part.Id == terminal);
        SmokeChecks.ExpectAbove(bay.Board.Pins.Count, 0, "the pins after looking at the powered log terminal");
    }

    /// <summary>Checks that the groups of <paramref name="board"/> are named after the ships of two seeds.</summary>
    public static void ExpectNames(EvidenceBoard board, int first, int second)
    {
        var tunables = DataFiles.Load<GeneratorTunables>(Shipyard.GeneratorFile);
        var expected = new[] { first, second }.Select(seed => ShipGenerator.Generate(seed, tunables).Stats.Nameplate);
        var named = board.Groups.Select(group => group.Ship.Name);
        SmokeChecks.ExpectEqual(string.Join("|", named), string.Join("|", expected), "the names of the board's groups");
    }
}
