using Godot;

namespace WriteOff.Game.Bay;

/// <summary>
/// Keeps the shredder's hopper out of the bay until the station has built the shredder: its box and sign are hidden
/// and its field catches nothing. The drop points are built again each time stock is sold, so this is applied each
/// physics frame, and writes only what differs.
/// </summary>
public static class HopperGate
{
    // The names the drop points give the nodes of the shredder's drop point: its id, then the suffixes.
    private const string Id = "shredder";

    /// <summary>Lets the hopper of <paramref name="drops"/> take scrap if <paramref name="built"/>, else hides it.</summary>
    public static void Apply(DropPoints drops, bool built)
    {
        if (drops.GetNodeOrNull<Area3D>(Id) is { } field && field.Monitoring != built)
        {
            field.Monitoring = built;
        }

        Show(drops.GetNodeOrNull<Node3D>($"{Id}_box"), built);
        Show(drops.GetNodeOrNull<Node3D>($"{Id}_sign"), built);
    }

    private static void Show(Node3D? node, bool visible)
    {
        if (node is not null && node.Visible != visible)
        {
            node.Visible = visible;
        }
    }
}
