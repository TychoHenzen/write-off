using System.Collections.Generic;
using Godot;

namespace WriteOff.Game.Common;

/// <summary>Throws away the nodes that building something again replaces.</summary>
public static class Discarding
{
    /// <summary>
    /// Takes each node out of the scene tree at once, so no ray, physics step or name lookup finds it again, and frees
    /// it when the frame is done.
    /// </summary>
    public static void Discard(this IEnumerable<Node> nodes)
    {
        foreach (var node in nodes)
        {
            node.GetParent().RemoveChild(node);
            node.QueueFree();
        }
    }
}
