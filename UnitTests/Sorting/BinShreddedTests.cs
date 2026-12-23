using WriteOff.Core.Materials;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

/// <summary>What the shredder sends to the light alloy bin of <see cref="Drops"/>.</summary>
public sealed class BinShreddedTests
{
    private static readonly ShreddedLot Lot = new(86, 14);

    [Fact]
    public static void Of_OnlyShreddedMetal_GradesByTheShareThatIsMetal()
    {
        var report = Of(Lot);

        Assert.Equal(0, report.Count);
        Assert.Equal(100, report.Mass);
        Assert.Equal(new BinGrade(0.86, Grade.C), report.Graded);
        Assert.Null(report.Worst);
    }

    [Fact]
    public static void Of_ShreddedMetalAndAPiece_PurityCountsBoth() =>
        Assert.Equal(new BinGrade(146.0 / 160, Grade.B), Of(Lot, Drops.Lump("panel", 0, 60)).Graded);

    [Fact]
    public static void Text_ShreddedMetal_HasALineOfItsOwn() =>
        Assert.Equal(
            "Light alloy bin\n100 kg shredded\n86% light alloy, grade C\nWorth 120 credits",
            Of(Lot).Text);

    [Fact]
    public static void Text_PieceAndShreddedMetal_TheShreddedMassLeavesThePieceLine()
    {
        var text = Of(Lot, Drops.Lump("panel", 0, 60)).Text;

        Assert.Contains("1 piece, 60 kg\n100 kg shredded", text, StringComparison.Ordinal);
    }

    [Fact]
    public static void Lot_ShreddedBin_PaysAsItsGrade()
    {
        var lot = Assert.Single(ReportStock.Of([Of(Lot)]));

        Assert.Equal(new StockLot("light_alloy", Grade.C, 100), lot);
    }

    [Fact]
    public static void Plus_TwoLots_AddsMetalAndFines() =>
        Assert.Equal(new ShreddedLot(100, 20), Lot.Plus(new(14, 6)));

    private static BinReport Of(ShreddedLot shredded, params Piece[] pieces) =>
        BinReport.Of(Drops.AlloyBin, new BinContents { Pieces = pieces, Shredded = shredded }, Pricing.Terms);
}
