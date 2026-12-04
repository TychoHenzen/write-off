using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Game.Player;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Bay;

/// <summary>
/// The free pieces something else moves: each one a drop point draws in, and the one the grapple holds.
/// </summary>
public static class PiecesInUse
{
    /// <summary>
    /// The pieces <paramref name="drops"/> draw in, and the one <paramref name="player"/>'s grapple holds.
    /// </summary>
    public static HashSet<RigidBody3D> Of(DropPoints drops, EvaPlayer player, ShipBodies bodies)
    {
        var inUse = drops.Caught().ToHashSet();
        var tether = player.Tools.Hand.Grapple.Tether;
        if (tether is not null && bodies.Of(tether.Part) is RigidBody3D held)
        {
            inUse.Add(held);
        }

        return inUse;
    }
}
