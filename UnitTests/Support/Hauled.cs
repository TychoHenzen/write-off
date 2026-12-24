using WriteOff.Core.Generation;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;

namespace WriteOff.UnitTests.Support;

/// <summary>Generated haulers built from the shipped data files, for the tests of the generated ship.</summary>
internal static class Hauled
{
    public static readonly GeneratorTunables Tunables = DataFile.Load<GeneratorTunables>("generator.json");

    /// <summary>The first seed whose hauler had a fire in its past.</summary>
    public static readonly int Burnt = FirstSeed(ship => ship.History.Count > 0);

    /// <summary>The first seed whose hauler's past holds nothing.</summary>
    public static readonly int Unburnt = FirstSeed(ship => ship.History.Count == 0);

    /// <summary>The first seed whose hauler's past holds nothing and which no previous-owner note asks for.</summary>
    public static readonly int Bare = FirstSeed(ship => ship.History.Count == 0 && ship.Notes.Count == 0);

    /// <summary>The first seed whose Halvorsen hauler wears the serial of a Meridian ship.</summary>
    public static readonly int Swapped = FirstSeed(ship =>
        ship.Stats.Maker == ShipMaker.HalvorsenYards && Says(ship, "new name"));

    /// <summary>The first seed whose hauler the registry lists as lost with all hands.</summary>
    public static readonly int Lost = FirstSeed(ship => Says(ship, "lost with"));

    /// <summary>The first seed whose hauler wears its own serial, which the registry lists as written off.</summary>
    public static readonly int Honest = FirstSeed(ship => Says(ship, "written off"));

    /// <summary>The hauler of <paramref name="seed"/>, with the past the shipped data file makes likely.</summary>
    public static GeneratedShip Ship(int seed) => ShipGenerator.Draft(seed, Tunables);

    /// <summary>An odd seed gives a Halvorsen hauler and an even one a Meridian hauler.</summary>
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

    private static int FirstSeed(Func<GeneratedShip, bool> wanted) =>
        Enumerable.Range(1, 200).First(seed => wanted(Ship(seed)));
}
