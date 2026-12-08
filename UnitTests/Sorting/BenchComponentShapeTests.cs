using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

/// <summary>
/// The blocks the bench of <see cref="Drops"/> leaves: cubes packed at 100 kg a cubic metre, 0.25 m at least and 0.1 m
/// apart, and how it brings them back into its box.
/// </summary>
public sealed class BenchComponentShapeTests
{
    [Fact]
    public static void Step_PanelStripped_EachComponentIsACubeSizedByItsMass()
    {
        var stripped = Benches.Strip(Benches.Plated, new PartId("panel-port-1a"));

        var sizes = stripped.Components.Select(id => stripped.Graph.Part(id).Shape.Bounds().Size).ToList();

        float[] masses = [4, 2, 6, 48];
        Assert.All(
            sizes.Zip(masses),
            each => AssertVector.Near(new Vector3(MathF.Cbrt(each.Second / 100)), each.First));
    }

    [Fact]
    public static void Step_TinyOffcut_ItsLightComponentKeepsTheShortestEdge()
    {
        var sliced = Slicing.Slice(Benches.Plated, Plates.AtX("panel-port-1a", 0.4f), 0);

        var stripped = Benches.Strip(sliced.Graph, sliced.Offcut);

        var ferrous = stripped.Graph.Part(stripped.Components[1]);
        AssertVector.Near(new Vector3(0.25f), ferrous.Shape.Bounds().Size);
        Assert.Equal("0.2 kg ferrous from panel-port-1a-cut1", ferrous.Name);
    }

    [Fact]
    public static void Step_PanelStripped_NoTwoComponentsOverlap()
    {
        var stripped = Benches.Strip(Benches.Plated, new PartId("panel-port-1a"));

        var boxes = stripped.Components.Select(id => stripped.Graph.Part(id).Shape.Bounds()).ToList();

        Assert.All(
            from a in Enumerable.Range(0, boxes.Count)
            from b in Enumerable.Range(a + 1, boxes.Count - a - 1)
            select (First: boxes[a], Second: boxes[b]),
            pair => Assert.False(Overlap(pair.First, pair.Second)));
    }

    [Fact]
    public static void ShiftInto_CentresInTheBox_DoNotMove() =>
        Assert.Equal(Vector3.Zero, new StripBench(Drops.Rules).ShiftInto([new(20, 0, 0), new(20.5f, 0.5f, 0)]));

    [Fact]
    public static void ShiftInto_CentresPastAFace_AllMoveInsideTogether() =>
        Assert.Equal(
            new Vector3(-0.25f, 0, 0.5f),
            new StripBench(Drops.Rules).ShiftInto([new(20.75f, 0, -1.5f), new(21.25f, 0, -0.5f)]));

    private static bool Overlap(Box first, Box second)
    {
        var apart = Vector3.Abs(first.Center - second.Center) * 2;
        var reach = first.Size + second.Size;
        return apart.X < reach.X && apart.Y < reach.Y && apart.Z < reach.Z;
    }
}
