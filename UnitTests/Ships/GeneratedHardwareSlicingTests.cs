using System.Numerics;
using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Ships;

/// <summary>
/// A generated hauler's airlock hatches are drawn as a model of their own, and the plate still slices as it did when it
/// was a plain box. A breaker or valve is a component, which no plane ever slices.
/// </summary>
public sealed class GeneratedHardwareSlicingTests
{
    [Theory]
    [Trait("Keeps", "slicing")]
    [InlineData(1)]
    [InlineData(2)]
    public static void Slice_GeneratedHatch_ConservesTheMassOfTheWhole(int seed)
    {
        var graph = Hauled.Graph(seed);

        var slices = HardwareParts.Looking(graph, AirlockEnds.HatchLook)
            .Select(hatch => Slicing.Slice(graph, Across(hatch), 0)).ToList();

        Assert.NotEmpty(slices);
        Assert.All(slices, sliced => Assert.Equal(
            graph.Parts.Sum(part => part.Mass), sliced.Graph.Parts.Sum(part => part.Mass), 6));
    }

    [Theory]
    [Trait("Keeps", "slicing")]
    [InlineData(1)]
    [InlineData(2)]
    public static void Slice_GeneratedHatch_GivesBothHalvesThePlainAirlockLook(int seed)
    {
        var graph = Hauled.Graph(seed);

        var slices = HardwareParts.Looking(graph, AirlockEnds.HatchLook)
            .Select(hatch => Slicing.Slice(graph, Across(hatch), 0)).ToList();

        Assert.NotEmpty(slices);
        Assert.All(slices, sliced => Assert.Equal(AirlockEnds.Look, sliced.Graph.Part(sliced.Part).Look));
        Assert.All(slices, sliced => Assert.Equal(AirlockEnds.Look, sliced.Graph.Part(sliced.Offcut).Look));
    }

    [Theory]
    [Trait("Keeps", "slicing")]
    [InlineData(1, "breaker")]
    [InlineData(1, "valve")]
    [InlineData(2, "breaker")]
    [InlineData(2, "valve")]
    public static void Cut_GeneratedBreakerOrValve_AllowsNoSlice(int seed, string look)
    {
        var graph = Hauled.Graph(seed);

        var parts = HardwareParts.Looking(graph, look);

        Assert.NotEmpty(parts);
        Assert.All(parts, part => Assert.Null(Slicing.Cut(graph, Across(part))));
    }

    // A plane through the middle of the part's box, level with the deck, which crosses the hatch's upright plate.
    private static PartSlice Across(Part part) =>
        new(part.Id, new Plane(Vector3.UnitY, -part.Shape.Bounds().Center.Y));
}
