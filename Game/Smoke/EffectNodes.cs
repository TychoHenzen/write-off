using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Smoke;

/// <summary>What the smoke scenes of a cut's flames, air and flights look at on a ship.</summary>
public static class EffectNodes
{
    /// <summary>Every node of kind <typeparamref name="T"/> anywhere below <paramref name="root"/>.</summary>
    public static List<T> Under<T>(Node root)
        where T : Node
    {
        var found = root.GetChildren().OfType<T>().ToList();
        foreach (var child in root.GetChildren())
        {
            found.AddRange(Under<T>(child));
        }

        return found;
    }

    /// <summary>
    /// Cuts the first joint of <paramref name="ship"/> whose cut blows a room out and sets a piece loose, which the air
    /// then throws out through the hole, and which a flight follows.
    /// </summary>
    public static void ThrowAPiece(ShipView ship)
    {
        var graph = ship.Graph;
        var cuts = graph.Joints.Select(joint => Severing.Sever(graph, joint.Id, 0));
        var blowout = cuts.FirstOrDefault(cut => cut.BlewOut && cut.Split is not null);
        SmokeChecks.ExpectEqual(blowout is not null, true, "whether a cut blows a room out and sets a piece loose");
        ship.Apply(blowout!);
    }
}
