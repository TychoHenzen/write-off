using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of #152 in the real bay, on the ship of seed 1. A power cell is plugged into the bridge console
/// the way the records key does it and unplugged again, and the driver then frees the console: it keeps its condition
/// and no sparks fly. A powered log terminal that the driver frees surges: it loses 40 points, and sparks fly.
/// </summary>
public partial class SurgeSmoke : Node
{
    private const double Arrival = 0.8;
    private static readonly PartId Console = ConsoleBolts.Console;
    private static readonly PartId Terminal = new("reactor4-log-terminal-3");
    private readonly ToolTunables _tools = DataFiles.Load<ToolTunables>("tools.json");

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        SmokeGui.SizeWindow(GetTree());
        await SmokeChecks.PhysicsFrames(GetTree(), 2);
        var ship = Bay.Ship;
        Wear(Console);
        await Unplugged();
        SmokeChecks.ExpectEqual(Condition(Console), Arrival, "the unplugged console's condition");
        SmokeChecks.ExpectEqual(Sparks(), 0, "the sparks of the console that was unplugged first");

        Wear(Terminal);
        ship.Apply(Computers.Plug(ship.Graph, Terminal));
        Free(Terminal);

        var surged = Arrival - _tools.Surge;
        SmokeChecks.ExpectEqual(Condition(Terminal), surged, "the powered terminal's condition");
        SmokeChecks.ExpectEqual(Sparks(), 1, "the sparks of the powered terminal that was freed");
        SmokeChecks.Pass(this);
    }

    // Taps the records key twice at the console, as a player does: it plugs a cell, then unplugs it.
    private async Task Unplugged()
    {
        await RecordsKeyCheck.ExpectPlugThenUnplug(Bay, Console);
        Free(Console);
    }

    // The part at its arrival condition, as example E12 starts from, without moving it or undoing a bolt.
    private void Wear(PartId part)
    {
        var graph = Bay.Ship.Graph;
        var worn = graph.Parts.Select(each => each.Id == part ? each with { Condition = Arrival } : each);
        Bay.Ship.Apply(new Knocked(new StructureGraph(graph.Keel, worn, graph.Joints), [part]));
    }

    // Undoes every joint of the part with the driver, the way the player's use key does.
    private void Free(PartId part)
    {
        while (Bay.Ship.Graph.JointsOf(part).Count > 0)
        {
            var joint = Bay.Ship.Graph.JointsOf(part)[0];
            Bay.Ship.Apply(SeverJob.For(ToolSelection.Start, joint, _tools)!.Perform(Bay.Ship.Graph));
        }
    }

    private double Condition(PartId part) => Math.Round(Bay.Ship.Graph.Part(part).Condition, 6);

    private int Sparks() => CutEffects.Of(Bay.Ship).GetChildren().OfType<SurgeSparks>().Count();
}
