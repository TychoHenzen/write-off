using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

/// <summary>
/// The pieces the Tender pays for. The ferrous bin is at 0, the parts rack at 8, the chute at 12 and the strip bench
/// at 20 along the row of <see cref="Drops"/>, and the rack takes components that hold no fluid.
/// </summary>
public sealed class DropSurveyForSaleTests
{
    private static readonly Piece Deck = Drops.Lump("deck", 100, 0);
    private static readonly Piece Pump = Drops.Lump("pump", 70, 0);
    private static readonly Piece Console = Drops.Lump("console", 60, 0);
    private static readonly Piece Strip = Drops.Lump("strip", 50, 0);
    private static readonly Piece Tank = new([Tanks.Ship.Part(Tanks.TankId)]);

    [Fact]
    public static void ForSale_PiecesInABinTheRackAndTheChute_ListsThemInTheFilesOrder()
    {
        var survey = Surveys.Of(Drops.At(Console, 12), Drops.At(Pump, 8), Drops.At(Deck, 0));

        Assert.Equal(["deck", "pump", "console"], survey.ForSale().Select(piece => piece.Name));
    }

    [Fact]
    public static void ForSale_PartTheRackRefuses_LeavesItOut()
    {
        var survey = Surveys.Of(Drops.At(Tank, 8), Drops.At(Pump, 8));

        Assert.Equal(["pump"], survey.ForSale().Select(piece => piece.Name));
    }

    [Fact]
    public static void ForSale_PieceOnTheStripBench_LeavesItOut() =>
        Assert.Empty(Surveys.Of(Drops.At(Strip, 20)).ForSale());

    [Fact]
    public static void ForSale_PieceInNoBox_LeavesItOut() => Assert.Empty(Surveys.Of(Drops.At(Pump, 30)).ForSale());

    [Fact]
    public static void ForSale_EveryKindOfPoint_AddsUpToTheMassOfTheStockLots()
    {
        var survey = Surveys.Of(
            Drops.At(Deck, 0), Drops.At(Pump, 8), Drops.At(Tank, 8), Drops.At(Console, 12), Drops.At(Strip, 20));

        var sold = ReportStock.Of(survey.Reports).Sum(lot => lot.Kilograms);

        Assert.Equal(sold, survey.ForSale().Sum(piece => piece.Mass));
    }
}
