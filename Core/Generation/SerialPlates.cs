using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>
/// Bolts the hauler's serial plate to the inside of its bow wall, in the bridge, with the serial painted on it facing
/// the stern, so a player reads the serial on the plate itself, and the registry's entry for it travels with the part.
/// </summary>
internal static class SerialPlates
{
    /// <summary>What a serial plate's id ends with, after the name of the place it is bolted to.</summary>
    public const string IdEnd = "-serial-plate";

    /// <summary>The look of a serial plate.</summary>
    public const string Look = "serial-plate";

    private const string Host = "bow-wall";

    public static void Add(ShipDraft draft, HullPlan plan, GeneratedShip ship)
    {
        var registry = plan.Tunables.Registry;
        var bow = plan.Rooms[0];
        var id = $"hull{IdEnd}";
        var center = new Vector3(
            bow.Across,
            plan.DeckLevel + registry.PlateHeight,
            bow.Fore + (registry.PlateSize.Z / 2));
        var face = center + new Vector3(0, 0, (registry.PlateSize.Z + plan.Thickness) / 2);
        var sign = new PartSign(ship.Plate.Serial, face, SignFacing.Aft);
        draft.Add(Stock.Part(PartKind.Component, id, new Box(center, registry.PlateSize)) with
        {
            Materials = registry.PlateMaterials,
            Look = Look,
            Signs = [sign],
            Registry = ship.Plate.Entry,
        });
        draft.Seam(JointKind.Bolt, Host, id);
    }
}
