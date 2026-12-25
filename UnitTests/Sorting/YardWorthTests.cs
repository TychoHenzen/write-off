using WriteOff.Core.Materials;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

/// <summary>
/// The signs of the shipped yard, from <c>sorting.json</c> and <c>prices.json</c>, over parts of the hand-built hauler.
/// </summary>
public sealed class YardWorthTests
{
    private static readonly SortingRules Sorting = DataFile.Load<SortingRules>("sorting.json");
    private static readonly PriceList Prices = DataFile.Load<PriceList>("prices.json");
    private static readonly StructureGraph Hauler = Haulers.Graph("hand-built");

    [Fact]
    [Trait("Example", "E1")]
    public static void Reports_CleanDeckInTheLightAlloyBin_WorthTwelveHundredCredits() =>
        Assert.Equal(
            "Light alloy bin\n1 piece, 300 kg\n100% light alloy, grade A\nWorth 1,200 credits",
            SignOf("light_alloy_bin", "deck-1"));

    [Fact]
    [Trait("Example", "E2")]
    public static void Reports_PanelAddedToThatBin_GradeBAndWorthLess() =>
        Assert.Equal(
            "Light alloy bin\n2 pieces, 360 kg\n96.7% light alloy, grade B\nWorth 864 credits\n" +
            "Dragging it down: panel-port-1a",
            SignOf("light_alloy_bin", "deck-1", "panel-port-1a"));

    [Fact]
    [Trait("Example", "E3")]
    public static void Reports_ConsoleInTheMixedChute_WorthFortyFiveCredits() =>
        Assert.Equal(
            "Mixed chute\n1 piece, 90 kg, pays as mixed scrap\nWorth 45 credits",
            SignOf("mixed_chute", "console"));

    [Fact]
    [Trait("Example", "E3")]
    public static void Reports_HullPlateInTheElectronicsBin_BelowGradeCPaysAsMixedScrap() =>
        Assert.Equal(
            "Electronics bin\n1 piece, 900 kg\n0% electronics, mixed scrap\nWorth 450 credits\n" +
            "Dragging it down: hull-port-1",
            SignOf("electronics_bin", "hull-port-1"));

    [Fact]
    [Trait("Example", "E5")]
    public static void Reports_OilDrainedFromThePump_TankFarmWorthSixtyCredits()
    {
        var tanks = new TankFarm();
        tanks.Pump(new Piece([Hauler.Part(new PartId("pump"))]).Fluids);

        var sign = Survey(tanks).Reports.Single(report => report.Point.Kind == DropKind.TankFarm).Text;

        Assert.Equal("Tank farm\n15 kg hydraulic oil\nWorth 60 credits", sign);
    }

    [Fact]
    public static void PriceProblems_ShippedFiles_EveryListedMaterialAndFluidPriced() =>
        Assert.Empty(Sorting.PriceProblems(Prices));

    private static string SignOf(string pointId, params string[] partIds)
    {
        var point = Sorting.DropPoints.Single(candidate => candidate.Id == pointId);
        var survey = Survey(new TankFarm());
        foreach (var id in partIds)
        {
            survey.Note(new LoosePiece(new Piece([Hauler.Part(new PartId(id))]), point.Center));
        }

        return survey.Reports.Single(report => report.Point.Id == pointId).Text;
    }

    private static DropSurvey Survey(TankFarm tanks) =>
        new(Sorting, Prices, new Stations(tanks, new StripBench(Sorting)) { Hazmat = Trading.Trade.Hazmat });
}
