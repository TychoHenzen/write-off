using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

/// <summary>What the workshop bench takes: a battery bank pulled out on its own.</summary>
public sealed class WorkshopReportTests
{
    private static readonly Piece Bank = new([Battery("reactor4-battery-bank-1", "battery-bank")]);

    [Fact]
    public static void Takes_ALooseBatteryBankByItsLookOrItsId_True()
    {
        Assert.True(WorkshopReport.Takes(Bank));
        Assert.True(WorkshopReport.Takes(new([Battery("battery-bank", "")])));
    }

    [Fact]
    public static void Takes_AnotherPartOrABankStillJoined_False()
    {
        var deck = Drops.Part("deck", 100, 0);

        Assert.False(WorkshopReport.Takes(new([deck])));
        Assert.False(WorkshopReport.Takes(new([deck, Battery("battery-bank", "")])));
        Assert.False(WorkshopReport.Takes(new([Battery("battery-bank", "pump")])));
    }

    [Fact]
    public static void Text_Idle_SaysToSetABatteryBankThere() =>
        Assert.Equal("Workshop bench\nSet a battery bank here to install it", Report().Text);

    [Fact]
    public static void Text_WithABank_SaysHowToInstallIt()
    {
        var report = Report(Bank);

        Assert.Same(Bank, report.Ready);
        Assert.Equal(
            "Workshop bench\nreactor4-battery-bank-1 ready to install\nAim at the bench and press MouseLeft",
            report.Text);
    }

    [Fact]
    public static void Text_OtherPieces_WhyEachIsNotInstalled()
    {
        var joined = new Piece([Drops.Part("deck", 900, 0), Battery("battery-bank", "")]);

        var report = Report(Drops.Lump("beam", 100, 0), joined, Bank, new([Battery("z-bank", "battery-bank")]));

        Assert.Equal(
            [
                "beam: nothing to install",
                "deck: the battery bank is still joined to other parts",
                "z-bank waits its turn",
            ],
            report.Others);
    }

    [Fact]
    public static void Reports_ABankOnTheBench_TheBenchReportsItAndTheTenderDoesNotBuyIt()
    {
        var survey = Surveys.Of(Drops.At(Bank, 24));

        Assert.Same(Bank, survey.Reports.OfType<WorkshopReport>().Single().Ready);
        Assert.Empty(survey.ForSale());
        Assert.Empty(ReportStock.Of(survey.Reports));
    }

    private static WorkshopReport Report(params Piece[] inside) =>
        WorkshopReport.Of(Drops.Workshop, inside, new WorkshopDesk("MouseLeft"));

    private static Part Battery(string id, string look) => Drops.Part(id, 20, 0) with { Look = look };
}
