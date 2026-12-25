using WriteOff.Core.Materials;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

public sealed class SortingRulesTests
{
    private static readonly SortingRules Rules = Drops.WithRecovery;

    [Fact]
    public static void Problems_TwoStreamsAndAScale_None() => Assert.Empty(Rules.Problems());

    [Fact]
    public static void Problems_NoStreams_SaysSo() =>
        Assert.Equal(
            ["materials must list at least one stream"],
            (Rules with { Catalog = [], DropPoints = Drops.Others }).Problems());

    [Fact]
    public static void Problems_StreamListedTwice_NamesIt() =>
        Assert.Equal(
            ["materials lists ferrous more than once"],
            (Rules with { Catalog = [.. Rules.Catalog, Drops.Listing("ferrous", "#000000")] }).Problems());

    [Fact]
    public static void Problems_ColourNotHex_NamesTheMaterial() =>
        Assert.Equal(
            ["materials.light_alloy.colour must be #rrggbb, was \"blue\""],
            (Rules with { Catalog = [Rules.Catalog[0], Drops.Listing("light_alloy", "blue")] }).Problems());

    [Fact]
    public static void Problems_FluidListedTwice_NamesIt() =>
        Assert.Equal(
            ["fluids lists fuel more than once"],
            (Rules with { FluidIds = ["fuel", "fuel"] }).Problems());

    [Fact]
    public static void Problems_BadScale_PrefixedWithGrades() =>
        Assert.Equal(
            ["grades.b must be below a, was 0.99"],
            (Rules with { Grades = Rules.Grades with { B = 0.99 } }).Problems());

    [Fact]
    public static void Problems_EmptyRackAndStillCatch_PrefixedWithTheirKeys() =>
        Assert.Equal(
            ["parts_rack.kinds must list at least one kind of part", "catch.angular_damp must be above 0, was 0"],
            (Rules with { PartsRack = new RackRule { Kinds = [] }, Catch = Rules.Catch with { AngularDamp = 0 } })
                .Problems());

    [Fact]
    public static void Problems_NoLinearDamp_SaysSo() =>
        Assert.Equal(
            ["catch.linear_damp must be above 0, was -1"],
            (Rules with { Catch = Rules.Catch with { LinearDamp = -1 } }).Problems());

    [Fact]
    public static void Unlisted_ShipOfListedStreams_None() => Assert.Empty(Rules.Unlisted(ShipFiles.KeelAndPlate));

    [Fact]
    public static void Unlisted_PartOfAnUnlistedStream_NamesThePartAndStream()
    {
        var lamp = ShipFiles.Cube("lamp", [MaterialMass.Of(Streams.Copper, 2)]);
        var ship = ShipFiles.With([lamp], []);

        Assert.Equal(["lamp is made of copper, which is not a listed material"], Rules.Unlisted(ship));
    }

    [Fact]
    public static void Unlisted_PartWithNoMaterialOrFluidList_None()
    {
        var cube = ShipFiles.Cube("bare", null!);
        var bare = cube with { Fluids = null! };

        Assert.Empty(Rules.Unlisted(ShipFiles.With([bare], [])));
    }

    [Fact]
    public static void Unlisted_TankOfAnUnlistedFluid_NamesThePartAndFluid()
    {
        var tank = Tanks.Tank with { Fluids = [FluidMass.Of(new Fluid("coolant"), 5)] };

        Assert.Equal(["tank holds coolant, which is not a listed fluid"], Rules.Unlisted(ShipFiles.With([tank], [])));
    }
}
