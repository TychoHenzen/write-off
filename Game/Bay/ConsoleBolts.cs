using System.Linq;
using Godot;
using WriteOff.Core.Grappling;
using WriteOff.Core.Ships;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Bay;

/// <summary>
/// What the debug inputs of <see cref="TearDevKeys"/> that reach the states of example E11 do to the bridge console.
/// <see cref="LeaveLastBolt"/> has the hauler arrive with the console at 80% condition and undoes every bolt but the
/// last, through the driver's path, so the console stays bolted where it stands. <see cref="TearOut"/> then tears that
/// last bolt through <see cref="Tearing"/> and leaves the console where it hung.
/// </summary>
public sealed class ConsoleBolts(ShipView ship, GrappleTunables grapple)
{
    // Example E11 has the hauler arrive with the console at 80% condition. The ship of seed 1 wears it at 60%, so the
    // inputs set it to what the example says before the first bolt, and the tear then leaves 60%.
    private const double ArrivalCondition = 0.8;

    // ASSUMPTION: the capture tool docks the generated hauler of seed 1. Its console is the one at the bridge's front.
    public static readonly PartId Console = new("bridge1-console-0");

    /// <summary>
    /// Sets the console to its arrival condition and undoes its bolts but the last, which costs no condition.
    /// </summary>
    public void LeaveLastBolt()
    {
        if (!Bolted())
        {
            return;
        }

        // The condition goes onto the ship first, so a console the driver has already cut down to one bolt reads it too.
        var arrived = Arrived(ship.Graph);
        if (!ReferenceEquals(arrived, ship.Graph))
        {
            ship.Apply(new Knocked(arrived, [Console]));
        }

        UndoAllButLast(arrived);
    }

    /// <summary>Tears the last bolt of the console loose, undoing the others first when they still hold it.</summary>
    public void TearOut()
    {
        if (!Bolted())
        {
            return;
        }

        var graph = UndoAllButLast(Arrived(ship.Graph));
        ship.Apply(Tearing.Tear(graph, Console, grapple.TearCondition));
        var body = (RigidBody3D)ship.Bodies.Of(Console);
        body.LinearVelocity = Vector3.Zero;
        body.AngularVelocity = Vector3.Zero;
    }

    private bool Bolted() => ship.Shown && ship.Graph.Has(Console) && ship.Graph.JointsOf(Console).Count > 0;

    // Undoes the console's bolts one by one through the driver's path until one holds, and shows each cut.
    private StructureGraph UndoAllButLast(StructureGraph graph)
    {
        while (graph.JointsOf(Console).Count > 1)
        {
            var undone = Severing.Sever(graph, graph.JointsOf(Console)[0].Id, 0);
            ship.Apply(undone);
            graph = undone.Graph;
        }

        return graph;
    }

    // The ship with the console as the example has it on arrival, unless a tear has already marked it.
    private static StructureGraph Arrived(StructureGraph graph) => graph.Part(Console).TearDamage > 0
        ? graph
        : new StructureGraph(
            graph.Keel,
            graph.Parts.Select(part => part.Id == Console ? part with { Condition = ArrivalCondition } : part),
            graph.Joints);
}
