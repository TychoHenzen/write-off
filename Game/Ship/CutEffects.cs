using Godot;

namespace WriteOff.Game.Ship;

/// <summary>
/// The fire, the air and the flights a live cut sets off on a ship. They all hang under one node of the ship, so they
/// belong to the ship and leave with it, whatever kinds of effect there are.
/// </summary>
public static class CutEffects
{
    private const string NodeName = "CutEffects";

    /// <summary>
    /// The one node of <paramref name="ship"/> that holds its effects, made on first use. It sits at the ship's origin
    /// with no turn, so what is added to it keeps the position it was given in the ship's frame.
    /// </summary>
    public static Node3D Of(ShipView ship)
    {
        var node = ship.GetNodeOrNull<Node3D>(NodeName);
        if (node is null)
        {
            node = new Node3D { Name = NodeName };
            ship.AddChild(node);
        }

        return node;
    }

    /// <summary>
    /// Takes every effect off <paramref name="ship"/> at once, with no fade. They are out of the tree before this
    /// returns, so the ship's children no longer list them, and their lights go dark at once.
    /// </summary>
    public static void Remove(ShipView ship)
    {
        var node = ship.GetNodeOrNull<Node3D>(NodeName);
        if (node is null)
        {
            return;
        }

        ship.RemoveChild(node);
        node.QueueFree();
    }
}
