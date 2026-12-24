using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Tools;

public sealed class ToolReadoutRegistryTests
{
    [Fact]
    [Trait("Example", "E1")]
    public static void Of_AimedAtTheSwappedHullPlate_ShowsTheRegistrysEntry()
    {
        var graph = Hauled.Graph(Hauled.Swapped);
        var plate = graph.Parts.Single(part => part.Id.Value == "hull-serial-plate");

        var lines = Lines(graph, plate);

        Assert.Equal($"Registry: {Hauled.Ship(Hauled.Swapped).Plate.Entry}", lines[^1]);
        Assert.Contains("active under a new name", lines[^1], StringComparison.Ordinal);
    }

    [Fact]
    public static void Of_AimedAtAPartWithoutASerial_ShowsNoRegistryLine()
    {
        var graph = Hauled.Graph(Hauled.Swapped);
        var wall = graph.Parts.Single(part => part.Id.Value == "bow-wall");

        Assert.DoesNotContain(Lines(graph, wall), line => line.StartsWith("Registry", StringComparison.Ordinal));
    }

    private static string[] Lines(StructureGraph graph, Part part)
    {
        var hand = ToolNumbers.Hand();
        hand.Step(graph, new Aim(part.Id, part.Shape.Bounds().Center, System.Numerics.Vector3.UnitX), 0);
        return ToolReadout.Of(hand, ToolNumbers.Panel).Split('\n');
    }
}
