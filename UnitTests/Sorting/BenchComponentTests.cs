using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

/// <summary>The ids and names of the components the bench of <see cref="Drops"/> leaves.</summary>
public sealed class BenchComponentTests
{
    [Fact]
    public static void Step_SliceStripSliceStrip_EveryComponentHasItsOwnId()
    {
        var sliced = Slicing.Slice(Benches.Plated, Plates.AtX("panel-port-1a", 0.25f), 0);
        var first = Benches.Strip(sliced.Graph, sliced.Offcut);
        var again = Slicing.Slice(first.Graph, Plates.AtX("panel-port-1a", 0.125f), 0);

        var second = Benches.Strip(again.Graph, again.Offcut);

        Assert.Equal(sliced.Offcut, again.Offcut);
        Assert.Equal(8, first.Components.Concat(second.Components).Distinct().Count());
    }

    [Fact]
    public static void Name_Component_ItsMassMaterialAndThePartItCameFrom()
    {
        var stripped = Benches.Strip(Benches.Plated, new PartId("panel-port-1a"));

        var names = stripped.Components.Select(id => stripped.Graph.Part(id).Name);

        Assert.Equal(
            [
                "4 kg copper from panel-port-1a",
                "2 kg ferrous from panel-port-1a",
                "6 kg insulation foam from panel-port-1a",
                "48 kg light alloy from panel-port-1a",
            ],
            names);
    }

    [Fact]
    public static void Name_SlicedComponent_WhatEachHalfHoldsNow()
    {
        var stripped = Benches.Strip(Benches.Plated, new PartId("panel-port-1a"));
        var ferrous = stripped.Components[1];

        var middle = stripped.Graph.Part(ferrous).Shape.Centroid.X;

        var sliced = Slicing.Slice(stripped.Graph, Plates.AtX(ferrous.Value, middle), 0);

        Assert.Equal("1 kg ferrous from panel-port-1a", sliced.Graph.Part(sliced.Part).Name);
        Assert.Equal("1 kg ferrous from panel-port-1a", sliced.Graph.Part(sliced.Offcut).Name);
    }
}
