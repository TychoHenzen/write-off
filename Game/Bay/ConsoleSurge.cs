using System.Linq;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Bay;

/// <summary>
/// What the debug inputs of <see cref="SurgeDevKeys"/> do to the bridge console to reach the states of example E12.
/// <see cref="Power"/> has the hauler arrive with the console at 80% condition and a power cell plugged into it, and
/// <see cref="Free"/> undoes its bolts with the driver's job, so the surge is the one a player's last bolt causes.
/// </summary>
public sealed class ConsoleSurge(ShipView ship, ToolTunables tools)
{
    // Example E12 has the hauler arrive with the console at 80% condition. The ship of seed 1 wears it at 60%.
    private const double ArrivalCondition = 0.8;

    private static PartId Console => ConsoleBolts.Console;

    /// <summary>Sets the console to its arrival condition and plugs a power cell into it, without moving it.</summary>
    public void Power()
    {
        if (!Bolted())
        {
            return;
        }

        var graph = ship.Graph;
        var worn = graph.Parts.Select(part => part.Id == Console ? part with { Condition = ArrivalCondition } : part);
        ship.Apply(new Knocked(new StructureGraph(graph.Keel, worn, graph.Joints), [Console]));
        ship.Apply(Computers.Plug(ship.Graph, Console));
    }

    /// <summary>Undoes every bolt of the console with the driver and leaves it where it hung.</summary>
    public void Free()
    {
        if (!Bolted())
        {
            return;
        }

        while (ship.Graph.JointsOf(Console).Count > 0)
        {
            var joint = ship.Graph.JointsOf(Console)[0];
            ship.Apply(SeverJob.For(ToolSelection.Start, joint, tools)!.Perform(ship.Graph));
        }

        var body = (RigidBody3D)ship.Bodies.Of(Console);
        body.LinearVelocity = Vector3.Zero;
        body.AngularVelocity = Vector3.Zero;
    }

    private bool Bolted() => ship.Shown && ship.Graph.Has(Console) && ship.Graph.JointsOf(Console).Count > 0;
}
