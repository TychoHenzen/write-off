using System.Globalization;
using System.Numerics;
using WriteOff.Core.Geometry;

namespace WriteOff.Core.Generation;

/// <summary>
/// What the relay's public registry of ships says about a hauler's serial plate. Most haulers wear their own serial,
/// which the registry lists as written off and dumped in the ring. A few were listed as lost with all hands and paid
/// out although they sit in the ring whole, and a few wear the serial of a ship of the other maker that still flies.
/// </summary>
internal static class ShipRegistry
{
    // The rows of noise points the rolls read, apart from every other seeded roll: the point (0, row, 0).
    private const int KindRow = 5;
    private const int NameRow = 6;
    private const int NumberRow = 7;
    private const int RenameRow = 8;
    private const int NumberSpan = 9000;
    private const int FirstNumber = 1000;

    /// <summary>The plate of the ship of <paramref name="seed"/>, made by <paramref name="maker"/>.</summary>
    public static SerialPlate PlateOf(int seed, ShipMaker maker, RegistryTunables registry)
    {
        var own = string.Concat(registry.PrefixOf(maker), "-", seed.ToString("0000", CultureInfo.InvariantCulture));
        var roll = (ValueNoise.At(At(KindRow), seed) + 1) / 2;
        if (roll < registry.SwappedChance)
        {
            return Swapped(seed, maker, registry);
        }

        var fate = roll < registry.SwappedChance + registry.LostChance
            ? "lost with all hands, insurance paid out"
            : "written off and dumped in the ring";
        return new SerialPlate(own, $"{own}, {ShipStats.NameOf(maker)} hauler, {fate}");
    }

    private static SerialPlate Swapped(int seed, ShipMaker maker, RegistryTunables registry)
    {
        var other = maker == ShipMaker.HalvorsenYards ? ShipMaker.MeridianKinetic : ShipMaker.HalvorsenYards;
        var number = FirstNumber + SeedRoll.Below(NumberSpan, seed, At(NumberRow));
        var serial = string.Concat(registry.PrefixOf(other), "-", number.ToString(CultureInfo.InvariantCulture));
        var old = SeedRoll.Below(registry.Names.Count, seed, At(NameRow));
        var renamed = (old + 1 + SeedRoll.Below(registry.Names.Count - 1, seed, At(RenameRow))) %
            registry.Names.Count;
        var entry = $"{serial}, {ShipStats.NameOf(other)} hauler {registry.Names[old]}, " +
            $"active under a new name, {registry.Names[renamed]}";
        return new SerialPlate(serial, entry);
    }

    private static Vector3 At(int row) => new(0, row, 0);
}
