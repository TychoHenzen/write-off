using WriteOff.Core.Materials;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

/// <summary>The light alloy bin of <see cref="Drops"/>, graded on the 98, 90 and 75% scale.</summary>
public sealed class BinReportTests
{
    private static readonly Piece Deck = Drops.Lump("deck", 0, 300);
    private static readonly Piece Panel = Drops.Lump("panel", 12, 48);
    private static readonly Piece Bracket = Drops.Lump("bracket", 12, 0);

    [Fact]
    public static void Of_Empty_NothingWeighedOrGraded()
    {
        var report = Of();

        Assert.Equal(0, report.Count);
        Assert.Equal(0, report.Mass);
        Assert.Null(report.Graded);
        Assert.Null(report.Worst);
    }

    [Fact]
    public static void Of_OnePurePiece_GradeAAndNoWorst()
    {
        var report = Of(Deck);

        Assert.Equal(new BinGrade(1, Grade.A), report.Graded);
        Assert.Null(report.Worst);
    }

    [Fact]
    public static void Of_PureAndMixed_PurityByMassAndTheMixedOneIsWorst()
    {
        var report = Of(Deck, Panel);

        Assert.Equal(new BinGrade(348.0 / 360, Grade.B), report.Graded);
        Assert.Equal("panel", report.Worst);
    }

    [Fact]
    public static void Of_LoneImpurePiece_ItIsWorst() => Assert.Equal("panel", Of(Panel).Worst);

    [Fact]
    public static void Of_TwoImpurePieces_TheOneWhoseRemovalHelpsMost() =>
        Assert.Equal("bracket", Of(Deck, Panel, Bracket).Worst);

    [Fact]
    public static void Of_TwoEqualImpurePieces_FirstByName() =>
        Assert.Equal("a", Of(Deck, Drops.Lump("b", 12, 0), Drops.Lump("a", 12, 0)).Worst);

    [Fact]
    public static void Text_Empty_TitleAndEmpty() => Assert.Equal("Light alloy bin\nEmpty", Of().Text);

    [Fact]
    public static void Text_PureAndMixed_CountPurityGradeAndWorst() =>
        Assert.Equal(
            "Light alloy bin\n2 pieces, 360 kg\n96.7% light alloy, grade B\nWorth 864 credits\nDragging it down: panel",
            Of(Deck, Panel).Text);

    [Fact]
    public static void Text_OnePurePiece_NoWorstLine() =>
        Assert.Equal("Light alloy bin\n1 piece, 300 kg\n100% light alloy, grade A\nWorth 1,200 credits", Of(Deck).Text);

    [Fact]
    public static void Text_AllSteel_MixedScrap() =>
        Assert.Equal(
            "Light alloy bin\n1 piece, 12 kg\n0% light alloy, mixed scrap\nWorth 6 credits\nDragging it down: bracket",
            Of(Bracket).Text);

    private static BinReport Of(params Piece[] pieces) =>
        BinReport.Of(Drops.AlloyBin, new BinContents { Pieces = pieces }, Pricing.Terms);
}
