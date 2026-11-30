using WriteOff.Core.Materials;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

public sealed class SortingRulesTests
{
    private static readonly SortingRules Rules = new()
    {
        Materials = [Streams.Ferrous, Streams.LightAlloy],
        Fluids = [Tanks.Fuel, Tanks.Water],
        Grades = new GradeScale { A = 0.98, B = 0.9, C = 0.75 },
    };

    [Fact]
    public static void Problems_TwoStreamsAndAScale_None() => Assert.Empty(Rules.Problems());

    [Fact]
    public static void Problems_NoStreams_SaysSo() =>
        Assert.Equal(["materials must list at least one stream"], (Rules with { Materials = [] }).Problems());

    [Fact]
    public static void Problems_StreamListedTwice_NamesIt() =>
        Assert.Equal(
            ["materials lists ferrous more than once"],
            (Rules with { Materials = [Streams.Ferrous, Streams.Ferrous] }).Problems());

    [Fact]
    public static void Problems_FluidListedTwice_NamesIt() =>
        Assert.Equal(
            ["fluids lists fuel more than once"],
            (Rules with { Fluids = [Tanks.Fuel, Tanks.Fuel] }).Problems());

    [Fact]
    public static void Problems_BadScale_PrefixedWithGrades() =>
        Assert.Equal(
            ["grades.b must be below a, was 0.99"],
            (Rules with { Grades = Rules.Grades with { B = 0.99 } }).Problems());

    [Fact]
    public static void Unlisted_ShipOfListedStreams_None() => Assert.Empty(Rules.Unlisted(ShipFiles.KeelAndPlate));

    [Fact]
    public static void Unlisted_PartOfAnUnlistedStream_NamesThePartAndStream()
    {
        var lamp = ShipFiles.Cube("lamp", [new MaterialMass { Material = Streams.Copper, Mass = 2 }]);
        var ship = ShipFiles.With([lamp], []);

        Assert.Equal(["lamp is made of copper, which is not a listed material"], Rules.Unlisted(ship));
    }

    [Fact]
    public static void Unlisted_PartWithNoMaterialOrFluidList_None()
    {
        var bare = ShipFiles.Cube("bare", null!) with { Fluids = null! };

        Assert.Empty(Rules.Unlisted(ShipFiles.With([bare], [])));
    }

    [Fact]
    public static void Unlisted_TankOfAnUnlistedFluid_NamesThePartAndFluid()
    {
        var tank = Tanks.Tank with { Fluids = [Tanks.Of(new Fluid("coolant"), 5)] };

        Assert.Equal(["tank holds coolant, which is not a listed fluid"], Rules.Unlisted(ShipFiles.With([tank], [])));
    }
}
