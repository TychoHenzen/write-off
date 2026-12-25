using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Power;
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

    // Pulls a cell loose, sets it beside the console, and presses the records key's plug twice: it plugs, then unplugs.
    private async Task Unplugged()
    {
        var ship = Bay.Ship;
        var cell = new PartCutter(ship).CutFree(Computers.IsPowerCell);
        SmokeChecks.ExpectEqual(cell is not null, true, "whether a battery bank could be loosened");
        var body = (RigidBody3D)ship.Bodies.Of(cell!.Id);
        var near = Middle(Console) + Vector3.Up;
        Teleport.Body(body, new Transform3D(body.GlobalBasis, body.GlobalPosition + near - Middle(cell.Id)));
        await SmokeChecks.PhysicsFrames(GetTree(), 2);
        var plugs = new ComputerPlugs(Bay, new ShipComputers(DataFiles.Load<PowerTunables>("power.json"), "key"));

        plugs.Press(Console);
        SmokeChecks.ExpectEqual(Powered(), true, "whether the cell powered the console");
        plugs.Press(Console);
        SmokeChecks.ExpectEqual(Powered(), false, "whether the second press unplugged it");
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

    private bool Powered() => Bay.Ship.Graph.Part(Console).Powered;

    private double Condition(PartId part) => Math.Round(Bay.Ship.Graph.Part(part).Condition, 6);

    private int Sparks() => CutEffects.Of(Bay.Ship).GetChildren().OfType<SurgeSparks>().Count();

    private Vector3 Middle(PartId part) =>
        Bay.Ship.Bodies.Of(part).ToGlobal(Bay.Ship.Graph.Part(part).Shape.Centroid.ToGodot());
}
