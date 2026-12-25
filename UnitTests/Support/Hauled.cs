using WriteOff.Core.Generation;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;

namespace WriteOff.UnitTests.Support;

/// <summary>Generated haulers built from the shipped data files, for the tests of the generated ship.</summary>
internal static class Hauled
{
    public static readonly GeneratorTunables Tunables = DataFile.Load<GeneratorTunables>("generator.json");

    // Each search runs when a test first reads its seed, so a data change that leaves one without a match fails only
    // the tests that need it.
    private const int SeedRange = 200;

    private static readonly Lazy<int> BurntSeed = Searched("Burnt", ship => ship.History.Count > 0);
    private static readonly Lazy<int> UnburntSeed = Searched("Unburnt", ship => ship.History.Count == 0);

    private static readonly Lazy<int> BareSeed = Searched("Bare", ship => ship.History.Count + ship.Notes.Count == 0);

    private static readonly Lazy<int> SwappedSeed = Searched(
        "Swapped",
        ship => ship.Stats.Maker == ShipMaker.HalvorsenYards && Says(ship, "new name"));

    private static readonly Lazy<int> LostSeed = Searched("Lost", ship => Says(ship, "lost with"));
    private static readonly Lazy<int> HonestSeed = Searched("Honest", ship => Says(ship, "written off"));

    /// <summary>The first seed whose hauler had a fire in its past.</summary>
    public static int Burnt => BurntSeed.Value;

    /// <summary>The first seed whose hauler's past holds nothing.</summary>
    public static int Unburnt => UnburntSeed.Value;

    /// <summary>The first seed whose hauler's past holds nothing and which no previous-owner note asks for.</summary>
    public static int Bare => BareSeed.Value;

    /// <summary>The first seed whose Halvorsen hauler wears the serial of a Meridian ship.</summary>
    public static int Swapped => SwappedSeed.Value;

    /// <summary>The first seed whose hauler the registry lists as lost with all hands.</summary>
    public static int Lost => LostSeed.Value;

    /// <summary>The first seed whose hauler wears its own serial, which the registry lists as written off.</summary>
    public static int Honest => HonestSeed.Value;

    /// <summary>The ship of <paramref name="seed"/>, with the past the shipped data file makes likely.</summary>
    public static GeneratedShip Ship(int seed) => ShipGenerator.Draft(seed, Tunables);

    /// <summary>The ships of the seeds from 1 to <paramref name="last"/> that are haulers, in seed order.</summary>
    public static IEnumerable<GeneratedShip> Haulers(int last) =>
        Enumerable.Range(1, last).Select(Ship).Where(ship => ship.Stats.Role == ShipRole.Hauler);

    /// <summary>The seeds from 1 to <paramref name="last"/> whose ship is a <paramref name="maker"/> hauler.</summary>
    public static IReadOnlyList<int> HaulerSeeds(ShipMaker maker, int last) =>
        [.. Haulers(last).Where(ship => ship.Stats.Maker == maker).Select(ship => ship.Seed)];

    /// <summary>The ship file the generator builds for the seed.</summary>
    public static ShipDefinition Definition(int seed) => GeneratedShipAssembly.Define(Ship(seed), Tunables);

    public static StructureGraph Graph(int seed) => ShipAssembly.Assemble(
        Definition(seed),
        DataFile.Load<StructureTunables>("structure.json"),
        "generated");

    /// <summary>The cargo modules of <paramref name="ship"/>, on its spine and beside it.</summary>
    public static int Holds(GeneratedShip ship) =>
        ship.Modules.Count(module => module.Kind == ModuleKind.Cargo) +
        ship.Pods.Count(pod => pod.Kind == ModuleKind.Cargo);

    /// <summary>
    /// The parts of the hauler of <paramref name="seed"/> that are boxes, all but the slabs of its skin. A slab's
    /// bounds say nothing of where it lies, so a check of where boxes stand leaves the slabs out.
    /// </summary>
    public static IReadOnlyList<PartDefinition> BoxParts(int seed) =>
        [.. Definition(seed).Parts.Where(part => part.Slab is null)];

    public static Box Bounds(PartDefinition part) => new(part.Center, part.Size);

    public static IEnumerable<PartDefinition> Named(ShipDefinition ship, string prefix) =>
        ship.Parts.Where(part => part.Id.StartsWith(prefix, StringComparison.Ordinal));

    private static bool Says(GeneratedShip ship, string words) =>
        ship.Plate.Entry.Contains(words, StringComparison.Ordinal);

    private static Lazy<int> Searched(string name, Func<GeneratedShip, bool> wanted) => new(() =>
    {
        foreach (var seed in Enumerable.Range(1, SeedRange))
        {
            if (Ship(seed) is { Stats.Role: ShipRole.Hauler } ship && wanted(ship))
            {
                return seed;
            }
        }

        throw new InvalidOperationException(
            $"Hauled.{name}: no seed from 1 to {SeedRange} gives a hauler of that kind with the shipped data files.");
    });
}
