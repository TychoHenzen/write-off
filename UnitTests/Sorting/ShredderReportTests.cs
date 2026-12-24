using WriteOff.Core.Materials;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

public sealed class ShredderReportTests
{
    [Fact]
    public static void Text_AnEmptyHopper_SaysSo() =>
        Assert.Equal("Shredder\nHopper: empty", ShredderReport.Of(Drops.Shredder, []).Text);

    [Fact]
    public static void Text_ScrapInTheHopper_CountsPiecesAndMass() =>
        Assert.Equal(
            "Shredder\nHopper: 2 pieces, 30 kg",
            ShredderReport.Of(Drops.Shredder, [Drops.Lump("a", 10, 10), Drops.Lump("b", 5, 5)]).Text);

    [Fact]
    [Trait("Example", "E4")]
    public static void Reports_ScrapTippedInTheHopper_IsNotStockUntilTheShredderSortsIt()
    {
        var survey = Surveys.Of(Drops.At(Drops.Lump("hull", 60, 40), 28));

        Assert.Empty(ReportStock.Of(survey.Reports));
        Assert.Single(survey.InHopper());
    }

    [Fact]
    [Trait("Example", "E4")]
    public static void Reports_ShreddedMetalInTheBins_IsStockAtGradeBAndC()
    {
        var stock = new ShredderStock();
        stock.Add(Trading.Modules.Shredder.Shred([Drops.Lump("hull", 60, 40)]));
        var survey = Surveyed(stock);

        var lots = ReportStock.Of(survey.Reports);

        Assert.Equal(["ferrous", "light_alloy"], lots.Select(lot => lot.Channel));
        Assert.All(lots, lot => Assert.NotEqual(Grade.A, lot.Grade));
    }

    [Fact]
    public static void Reports_StockSentAfterTheLastLook_RebuildsOnlyThatBin()
    {
        var stock = new ShredderStock();
        var survey = Surveyed(stock);
        var before = survey.Reports;

        stock.Add([new("light_alloy", new(8, 2))]);

        Assert.Equal([0, 2, 3, 4, 5, 6, 7], Surveys.Kept(before, survey.Reports));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    [Trait("Keeps", "chute")]
    public static void Reports_ScrapInTheMixedChute_StillSellsAsMixedScrapWhetherOrNotTheShredderHasWork(bool sorted)
    {
        var stock = new ShredderStock();
        if (sorted)
        {
            stock.Add(Trading.Modules.Shredder.Shred([Drops.Lump("hull", 60, 40)]));
        }

        var lots = ReportStock.Of(Surveyed(stock, Drops.At(Drops.Lump("junk", 30, 10), 12)).Reports);

        Assert.Contains(new StockLot(ReportStock.MixedScrap, null, 40), lots);
    }

    private static DropSurvey Surveyed(ShredderStock stock, params LoosePiece[] loose)
    {
        var survey = new DropSurvey(Drops.Rules, Pricing.List, new Stations(new TankFarm(), new StripBench(Drops.Rules))
        {
            Shredded = stock,
        });
        foreach (var piece in loose)
        {
            survey.Note(piece);
        }

        return survey;
    }
}
