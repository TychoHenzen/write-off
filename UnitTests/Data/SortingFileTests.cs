using WriteOff.Core.Materials;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Data;

/// <summary>The shipped sorting file loads, and fits the design's streams, fluids and grade scale.</summary>
public sealed class SortingFileTests
{
    private static readonly SortingRules Sorting = DataFile.Load<SortingRules>("sorting.json");

    [Fact]
    public static void SortingJson_Loads_TheSixStreamsOfMilestoneOne() =>
        Assert.Equal(
            [Streams.Ferrous, Streams.LightAlloy, Streams.Copper, Streams.Electronics, Streams.Polymer,
                Streams.InsulationFoam],
            Sorting.Materials);

    [Fact]
    public static void SortingJson_Materials_EachADistinctOverlayColour() =>
        Assert.Distinct(Sorting.Catalog.Select(entry => Rgb.Parse(entry.Colour)));

    [Fact]
    public static void SortingJson_Fluids_TheSixTheDesignNames() =>
        Assert.Equal(
            ["fuel", "oxidiser", "coolant", "water", "hydraulic_oil", "breathing_gas"],
            Sorting.Fluids.Select(fluid => fluid.Id));

    [Fact]
    public static void SortingJson_Grades_TheScaleTheDesignNames() =>
        Assert.Equal(new GradeScale { A = 0.98, B = 0.9, C = 0.75 }, Sorting.Grades);

    [Fact]
    public static void SortingJson_PartsRack_TakesComponents() =>
        Assert.Equal([PartKind.Component], Sorting.PartsRack.Kinds);

    [Fact]
    public static void SortingJson_DropPoints_ABinPerStreamThenRackChuteTankFarmAndTheBenches() =>
        Assert.Equal(
            [DropKind.Bin, DropKind.Bin, DropKind.Bin, DropKind.Bin, DropKind.Bin, DropKind.Bin, DropKind.PartsRack,
                DropKind.MixedChute, DropKind.TankFarm, DropKind.StripBench, DropKind.WorkshopBench,
                DropKind.Shredder, DropKind.RecoveryBay, DropKind.HazmatLocker],
            Sorting.DropPoints.Select(point => point.Kind));

    [Fact]
    public static void SortingJson_StripBench_FiveSecondsForTheWallPanel()
    {
        var panel = DataFile.Load<ShipDefinition>("hauler.json").Parts.Single(part => part.Id == "panel-port-1a");
        var mass = panel.Materials.Sum(entry => entry.Mass);

        Assert.Equal(5, Sorting.StripBench.Setup + (mass / Sorting.StripBench.Rate), 3);
    }

    [Fact]
    public static void HaulerJson_EveryMaterialAndFluid_IsListed() =>
        Assert.Empty(Sorting.Unlisted(DataFile.Load<ShipDefinition>("hauler.json")));
}
