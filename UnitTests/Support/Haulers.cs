using WriteOff.Core.Ships;
using Xunit;

namespace WriteOff.UnitTests.Support;

/// <summary>
/// The haulers the bay's data files must fit: the hand-built one, and every generated ship of a batch (seeds 1 to 12,
/// odd seeds Halvorsen and even seeds Meridian), so a change to a hull's width or length fails here, not in the bay.
/// </summary>
internal static class Haulers
{
    private const int BatchSize = 12;

    private static readonly Dictionary<string, Func<StructureGraph>> Built = Build();

    public static TheoryData<string> All => new(Built.Keys);

    public static StructureGraph Graph(string name) => Built[name]();

    private static Dictionary<string, Func<StructureGraph>> Build()
    {
        var built = new Dictionary<string, Func<StructureGraph>>(StringComparer.Ordinal)
        {
            ["hand-built"] = () => ShipAssembly.Assemble(
                DataFile.Load<ShipDefinition>("hauler.json"),
                DataFile.Load<StructureTunables>("structure.json"),
                "hauler.json"),
        };
        foreach (var seed in Enumerable.Range(1, BatchSize))
        {
            var maker = seed % 2 == 1 ? "Halvorsen" : "Meridian";
            built[$"{maker}, seed {seed}"] = () => Hauled.Graph(seed);
        }

        return built;
    }
}
