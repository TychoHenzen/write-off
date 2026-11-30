using WriteOff.Core.Materials;

namespace WriteOff.UnitTests.Support;

/// <summary>The material streams <c>Data/sorting.json</c> lists, for tests that name one.</summary>
internal static class Streams
{
    public static readonly Material Ferrous = new("ferrous");
    public static readonly Material LightAlloy = new("light_alloy");
    public static readonly Material Copper = new("copper");
    public static readonly Material Electronics = new("electronics");
    public static readonly Material Polymer = new("polymer");
    public static readonly Material InsulationFoam = new("insulation_foam");
}
