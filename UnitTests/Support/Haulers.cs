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

    private static readonly Dictionary<string, Func<StructureGraph>> Built = new Dictionary<string, Func<StructureGraph>>(
        StringComparer.Ordinal)
    {
        ["hand-built"] = () => ShipAssembly.Assemble(
            DataFile.Load<ShipDefinition>("hauler.json"),
            DataFile.Load<StructureTunables>("structure.json"),
            "hauler.json"),
    }.Concat(Enumerable.Range(1, BatchSize).Select(seed => KeyValuePair.Create(
        $"{(seed % 2 == 1 ? "Halvorsen" : "Meridian")}, seed {seed}",
        (Func<StructureGraph>)(() => Hauled.Graph(seed))))).ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);

    public static TheoryData<string> All => new(Built.Keys);

    public static StructureGraph Graph(string name) => Built[name]();
}
