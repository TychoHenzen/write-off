using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

/// <summary>
/// What the light alloy bin of <see cref="Drops"/> would sell for: its whole mass at 4 credits a kg, times its grade's
/// multiplier, or at 0.5 a kg as mixed scrap below grade C.
/// </summary>
public sealed class BinWorthTests
{
    private static readonly Piece Deck = Drops.Lump("deck", 0, 300);
    private static readonly Piece Panel = Drops.Lump("panel", 12, 48);

    [Fact]
    public static void Of_Empty_WorthNothing() => Assert.Equal(0, Of().Worth);

    [Fact]
    [Trait("Example", "E1")]
    public static void Of_OneCleanDeck_WholeMassAtThePrice() => Assert.Equal(1200, Of(Deck).Worth);

    [Fact]
    [Trait("Example", "E2")]
    public static void Of_DeckAndPanel_GradeBPaysSixTenthsOfTheWholeMass() =>
        Assert.Equal(864, Of(Deck, Panel).Worth, 6);

    [Fact]
    public static void Of_PanelAlone_GradeCPaysThreeTenths() =>
        Assert.Equal(72, Of(Drops.Lump("panel", 10, 50)).Worth, 6);

    [Fact]
    [Trait("Example", "E3")]
    public static void Of_OnlyOffStreamMaterial_PaysAsMixedScrap() =>
        Assert.Equal(6, Of(Drops.Lump("bracket", 12, 0)).Worth);

    [Fact]
    public static void Of_DirtyPiece_WorthsLessThanTheCleanPieceAlone() =>
        Assert.True(Of(Deck, Panel).Worth < Of(Deck).Worth);

    [Fact]
    public static void Text_Empty_NoWorthLine() => Assert.DoesNotContain("Worth", Of().Text, StringComparison.Ordinal);

    [Fact]
    public static void Text_Loaded_WorthLineFollowsTheGradeLine()
    {
        var lines = Of(Deck, Panel).Text.Split('\n');

        Assert.Equal(["96.7% light alloy, grade B", "Worth 864 credits"], lines[2..4]);
    }

    private static BinReport Of(params Piece[] pieces) =>
        BinReport.Of(Drops.AlloyBin, new BinContents { Pieces = pieces }, Pricing.Terms);
}
