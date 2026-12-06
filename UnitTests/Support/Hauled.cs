using WriteOff.Core.Generation;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;

namespace WriteOff.UnitTests.Support;

/// <summary>Generated haulers built from the shipped data files, for the tests of the generated ship.</summary>
internal static class Hauled
{
    public static readonly GeneratorTunables Tunables = DataFile.Load<GeneratorTunables>("generator.json");

    /// <summary>An odd seed gives a Halvorsen hauler and an even one a Meridian hauler.</summary>
    public static ShipDefinition Definition(int seed) =>
        GeneratedShipAssembly.Define(ShipGenerator.Generate(seed), Tunables);

    public static StructureGraph Graph(int seed) => ShipAssembly.Assemble(
        Definition(seed),
        DataFile.Load<StructureTunables>("structure.json"),
        "generated");

    public static Box Bounds(PartDefinition part) => new(part.Center, part.Size);

    public static IEnumerable<PartDefinition> Named(ShipDefinition ship, string prefix) =>
        ship.Parts.Where(part => part.Id.StartsWith(prefix, StringComparison.Ordinal));
}
