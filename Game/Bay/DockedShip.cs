using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.Core.Tuning;
using WriteOff.Game.Common;

namespace WriteOff.Game.Bay;

/// <summary>The ship the bay breaks, by name and structure.</summary>
public sealed record DockedShip(string Name, StructureGraph Graph)
{
    private const string GeneratorFile = "generator.json";

    /// <summary>
    /// The hand-built ship in <paramref name="file"/>, or with no file the hauler the generator makes from the seed in
    /// <c>Data/generator.json</c>. A ship may only use the materials the sorting file lists, since each needs a bin.
    /// </summary>
    public static DockedShip Load(string file, StructureTunables structure, SortingRules sorting)
    {
        var ship = file.Length > 0 ? DataFiles.Load<ShipDefinition>(file) : Generated();
        var source = file.Length > 0 ? file : GeneratorFile;
        TuningJson.ThrowIfAny(sorting.Unlisted(ship), source);
        return new DockedShip(ship.Name, ShipAssembly.Assemble(ship, structure, source));
    }

    private static ShipDefinition Generated()
    {
        var tunables = DataFiles.Load<GeneratorTunables>(GeneratorFile);
        return GeneratedShipAssembly.Define(ShipGenerator.Generate(tunables.Seed), tunables);
    }
}
