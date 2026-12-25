using System;
using System.Linq;
using WriteOff.Core.Ships;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Bay;

/// <summary>
/// Cuts a part of the ship in the bay free of it, joint by joint, the way the cutter does. It takes only a part whose
/// joints are not live, because a joint that holds fuel or air would set a fire or blow a room out.
/// </summary>
public sealed class PartCutter(ShipView ship)
{
    /// <summary>
    /// The wanted part with the fewest joints that can be cut safely, cut out of the ship and now a free piece, or
    /// null when no such part is left.
    /// </summary>
    public Part? CutFree(Func<Part, bool> wanted)
    {
        var graph = ship.Graph;
        var part = graph.Parts.Where(wanted).Where(each => Cuttable(graph, each))
            .OrderBy(each => graph.JointsOf(each.Id).Count).ThenBy(each => each.Mass).FirstOrDefault();
        if (part is null)
        {
            return null;
        }

        foreach (var joint in graph.JointsOf(part.Id))
        {
            ship.Apply(Severing.Sever(ship.Graph, joint.Id, 0));
        }

        return ship.Graph.Part(part.Id);
    }

    /// <summary>Whether <paramref name="part"/> is joined to the ship and no joint of it holds fuel or air.</summary>
    public static bool Cuttable(StructureGraph graph, Part part)
    {
        var joints = graph.JointsOf(part.Id);
        return joints.Count > 0 && joints.All(joint => !LiveCut.Of(graph, joint).IsLive);
    }
}
