using System.Numerics;

namespace WriteOff.Core.Generation;

/// <summary>The arrangement a seed gives a ship of a role other than hauler, which has only its spine.</summary>
internal static class RoleLayout
{
    // The noise point the size roll reads, apart from every other seeded roll: the point (0, row, 0).
    private const int SizeRow = 17;

    public static ShipLayout Of(RoleTunables role, int seed)
    {
        var size = role.Sizes[SeedRoll.Below(role.Sizes.Count, seed, new Vector3(0, SizeRow, 0))];
        return new ShipLayout
        {
            Length = size.Length,
            Modules = [.. role.SpineWith(size.Holds).Select(kind => new ShipModule(kind))],
            Pods = [],
        };
    }
}
