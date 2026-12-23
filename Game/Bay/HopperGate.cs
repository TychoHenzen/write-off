using System.Linq;
using Godot;
using WriteOff.Core.Station;
using WriteOff.Core.Survival;

namespace WriteOff.Game.Bay;

/// <summary>
/// Keeps the shredder's hopper out of the bay until the station has built the shredder: its box and sign are hidden
/// and its field catches nothing. The drop points are built again each time stock is sold, so this is applied each
/// physics frame.
/// </summary>
public static class HopperGate
{
    // The names the drop points give the nodes of the shredder's drop point: its id, then the suffixes.
    private const string Id = "shredder";

    /// <summary>Opens the hopper of <paramref name="drops"/> once <paramref name="today"/> has a shredder.</summary>
    public static void Apply(DropPoints drops, StationDay today)
    {
        var built = today.Modules.Contains(ShredderTunables.Id);
        if (drops.GetNodeOrNull<Area3D>(Id) is { } field && field.Monitoring != built)
        {
            field.Monitoring = built;
        }

        foreach (var node in new[] { $"{Id}_box", $"{Id}_sign" })
        {
            if (drops.GetNodeOrNull<Node3D>(node) is { } shown)
            {
                shown.Visible = built;
            }
        }
    }
}
