using WriteOff.Core.Ships;

namespace WriteOff.UnitTests.Support;

/// <summary>The breakers, valves and airlock hatches of a generated hauler, found by the look they wear.</summary>
internal static class HardwareParts
{
    public static List<Part> Looking(StructureGraph graph, string look) =>
        [.. graph.Parts.Where(part => part.Look == look)];
}
