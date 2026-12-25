using WriteOff.Core.Generation;
using WriteOff.Core.Ships;

namespace WriteOff.UnitTests.Support;

/// <summary>Generated haulers that carry crew remains, for the tests of the crew roster and the recovery bay.</summary>
internal static class Remained
{
    private const int SeedRange = 200;

    // Each search runs when a test first reads its seed, so a data change that leaves one without a match fails only
    // the tests that need it.
    private static readonly Lazy<int> NamedSeed = Searched(
        "Named",
        ship => On(ship).Any(part => part.Signs.Count > 0));

    private static readonly Lazy<int> BareSeed = Searched(
        "Bare",
        ship => On(ship).Any(part => part.Signs.Count == 0));

    private static readonly Lazy<int> AloneSeed = Searched("Alone", ship => On(ship).Count == 0);

    /// <summary>The first seed whose hauler has a crew member's remains with a name tape.</summary>
    public static int Named => NamedSeed.Value;

    /// <summary>The first seed whose hauler has a crew member's remains with no name tape.</summary>
    public static int Bare => BareSeed.Value;

    /// <summary>The first seed whose hauler has no crew remains.</summary>
    public static int Alone => AloneSeed.Value;

    /// <summary>The crew remains in the hauler of <paramref name="seed"/>, as its ship file lists them.</summary>
    public static IReadOnlyList<PartDefinition> In(int seed) => On(Hauled.Ship(seed));

    /// <summary>The first crew remains in <paramref name="graph"/>, a hauler as the bay holds it.</summary>
    public static Part First(StructureGraph graph) => graph.Parts.First(Remains.Is);

    private static IReadOnlyList<PartDefinition> On(GeneratedShip ship) =>
        [.. GeneratedShipAssembly.Define(ship, Hauled.Tunables).Parts.Where(part => part.Look == Remains.Look)];

    private static Lazy<int> Searched(string name, Func<GeneratedShip, bool> wanted) => new(() =>
    {
        foreach (var seed in Enumerable.Range(1, SeedRange))
        {
            if (Hauled.Ship(seed) is { Stats.Role: ShipRole.Hauler } ship && wanted(ship))
            {
                return seed;
            }
        }

        throw new InvalidOperationException(
            $"Remained.{name}: no seed from 1 to {SeedRange} gives a hauler of that kind with the shipped data files.");
    });
}
