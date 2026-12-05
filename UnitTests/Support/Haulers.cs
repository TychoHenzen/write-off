using WriteOff.Core.Ships;
using Xunit;

namespace WriteOff.UnitTests.Support;

/// <summary>The haulers the bay's data files have to fit: the hand-built one, and a generated one of each maker.</summary>
public static class Haulers
{
    private static readonly Dictionary<string, Func<StructureGraph>> Built = new(StringComparer.Ordinal)
    {
        ["hand-built"] = () => ShipAssembly.Assemble(
            DataFile.Load<ShipDefinition>("hauler.json"),
            DataFile.Load<StructureTunables>("structure.json"),
            "hauler.json"),
        ["Halvorsen, seed 1"] = () => Hauled.Graph(1),
        ["Meridian, seed 2"] = () => Hauled.Graph(2),
    };

    public static TheoryData<string> All => new(Built.Keys);

    public static StructureGraph Graph(string name) => Built[name]();
}
