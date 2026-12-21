using WriteOff.Core.Materials;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;
namespace WriteOff.UnitTests.Sorting;
public sealed class ReportStockTests
{
    private const float Ferrous = 0;
    private const float Alloy = 4;
    private const float Rack = 8;
    private const float Chute = 12;

    private static IReadOnlyList<StockLot> Of(params LoosePiece[] loose) => ReportStock.Of(Surveys.Of(loose).Reports);

    [Fact]
    public static void Of_NothingSorted_IsNoLots() => Assert.Empty(Of());

    [Fact]
    public static void Of_PureBin_IsALotOfItsStreamAndGrade()
    {
        var lots = Of(Drops.At(Drops.Lump("deck", 300, 0), Ferrous));

        Assert.Equal([new StockLot("ferrous", Grade.A, 300)], lots);
    }

    [Fact]
    public static void Of_BinGradedBelowC_PaysAsMixedScrap()
    {
        var lots = Of(Drops.At(Drops.Lump("deck", 100, 100), Ferrous));

        Assert.Equal([new StockLot(ReportStock.MixedScrap, null, 200)], lots);
    }

    [Fact]
    public static void Of_PartsRack_IsALotOfTheTakenPartsMass()
    {
        var lots = Of(Drops.At(Drops.Lump("pump", 20, 5), Rack));

        Assert.Equal([new StockLot(ReportStock.Parts, null, 25)], lots);
    }

    [Fact]
    public static void Of_MixedChute_IsALotOfMixedScrap()
    {
        var lots = Of(Drops.At(Drops.Lump("heap", 30, 10), Chute));

        Assert.Equal([new StockLot(ReportStock.MixedScrap, null, 40)], lots);
    }

    [Fact]
    public static void Of_TwoBins_AreTwoLots()
    {
        var lots = Of(Drops.At(Drops.Lump("deck", 300, 0), Ferrous), Drops.At(Drops.Lump("panel", 0, 50), Alloy));

        Assert.Equal(["ferrous", "light_alloy"], lots.Select(lot => lot.Channel));
    }

    [Fact]
    public static void Of_TankFarm_IsALotOfAllTheFluids()
    {
        var tanks = new TankFarm();
        tanks.Pump([FluidMass.Of(new Fluid("fuel"), 12), FluidMass.Of(new Fluid("water"), 8)]);
        var reports = Surveys.Of(tanks, new StripBench(Drops.Rules)).Reports;

        Assert.Equal([new StockLot(ReportStock.Fluids, null, 20)], ReportStock.Of(reports));
    }
}
