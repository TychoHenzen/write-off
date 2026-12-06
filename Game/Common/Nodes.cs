using System.Collections.Generic;
using Godot;

namespace WriteOff.Game.Common;

/// <summary>What the nodes that build themselves again share.</summary>
public static class Nodes
{
    /// <summary>
    /// Takes each of <paramref name="nodes"/> out of the scene tree at once, so no ray, physics step or name lookup
    /// finds it again, and frees it when the frame is done.
    /// </summary>
    public static void Discard(IEnumerable<Node> nodes)
    {
        foreach (var node in nodes)
        {
            node.GetParent().RemoveChild(node);
            node.QueueFree();
        }
    }
}
