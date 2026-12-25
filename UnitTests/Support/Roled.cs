using WriteOff.Core.Generation;
using WriteOff.Core.Ships;

namespace WriteOff.UnitTests.Support;

/// <summary>The first few ships of each role, built from the shipped data files, for the tests of the outfit.</summary>
internal static class Roled
{
    private const int Taken = 4;

    public static IReadOnlyList<GeneratedShip> OfRole(ShipRole role) =>
    [
        .. ShipBatch.Of(Hauled.Tunables, role).Take(Taken)
            .Select(entry => ShipGenerator.Generate(entry.Seed, Hauled.Tunables)),
    ];

    public static IReadOnlyList<PartDefinition> Parts(GeneratedShip ship) => Hauled.Definition(ship.Seed).Parts;

    public static int Count(GeneratedShip ship, ModuleKind kind) => ship.Modules.Count(module => module.Kind == kind);
}
