using WriteOff.Core.Ships;

namespace WriteOff.Game.Ship;

/// <summary>The rigid bodies of the components the strip bench leaves behind.</summary>
public static class ComponentBodies
{
    /// <summary>
    /// Takes away the body of the stripped part, and gives each of its components a body of its own where that one
    /// was, moving as it moved.
    /// </summary>
    public static void Replace(ShipBodies bodies, Stripped stripped, PartLooks looks)
    {
        var whole = bodies.Of(stripped.Part);
        var before = PieceBodies.StateOf(whole);
        foreach (var component in stripped.Components)
        {
            var part = stripped.Graph.Part(component);
            var body = PieceBodies.Create(whole);
            whole.GetParent().AddChild(body);
            PartNodes.Add(body, part, looks.For(part));
            bodies.Put(component, body);
            bodies.Settle(body, stripped.Graph.PieceOf(component), before);
        }

        bodies.Remove(stripped.Part);
    }
}
