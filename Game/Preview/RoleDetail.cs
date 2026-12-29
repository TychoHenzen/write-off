using System;
using WriteOff.Core.Generation;
using WriteOff.Core.Ships;

namespace WriteOff.Game.Preview;

/// <summary>For visually similar ship roles, the filtered cards show their actual working equipment up close.</summary>
public static class RoleDetail
{
    public static bool Shows(Part part, ShipRole? role) => Shows(part.Id.Value, part.Look, role);

    public static bool Shows(string id, string look, ShipRole? role) => role switch
    {
        ShipRole.MiningTug => In(id, "rig") && look is "drill-rig" or "ore-bin",
        ShipRole.Patrol => In(id, "armoury") && look is "weapon-rack" or "console",
        ShipRole.SurveyShip => In(id, "lab") && look is "lab-bench" or "data-core",
        _ => false,
    };

    private static bool In(string id, string module) => id.StartsWith(module, StringComparison.Ordinal);
}
