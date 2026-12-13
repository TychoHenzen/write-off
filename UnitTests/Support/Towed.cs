using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.Core.Shuttle;

namespace WriteOff.UnitTests.Support;

/// <summary>The shipped tow beam and a generated hauler in tow, for the tests of towing.</summary>
internal static class Towed
{
    public static readonly TowTunables Towing = DataFile.Load<TowTunables>("towing.json");

    public static readonly ValueTunables Prices = Hauled.Tunables.Value;

    /// <summary>The hauler the tests tow, a Meridian hauler.</summary>
    public static readonly ShipDefinition Ship = Hauled.Definition(2);

    /// <summary>The part of the hauler that is worth the most.</summary>
    public static readonly PartDefinition Richest = Ship.Parts.MaxBy(Prices.PartWorth)!;

    /// <summary>The hauler in tow with nothing crushed yet.</summary>
    public static WreckDamage Fresh() => WreckDamage.Of(Ship, Prices, Towing);
}
