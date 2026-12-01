using WriteOff.Core.Materials;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

/// <summary>The strip bench's report and the clean material it sends to the bins.</summary>
public sealed class BenchReportTests
{
    [Fact]
    public static void Text_Idle_TitleAndEmpty() =>
        Assert.Equal("Strip bench\nEmpty", BenchReport.Of(Drops.Bench, [], new StripBench(Drops.Rules)).Text);

    [Fact]
    public static void Text_IdleWithARefusedPiece_WhyItIsRefused() =>
        Assert.Equal(
            "Strip bench\nbeam is all ferrous; bin it as it is",
            BenchReport.Of(Drops.Bench, [Drops.Lump("beam", 100, 0)], new StripBench(Drops.Rules)).Text);

    [Fact]
    public static void Text_Working_ThePartAndHowFarAlong()
    {
        var report = BenchReport.Of(Drops.Bench, [new Piece([Benches.Panel])], Benches.Working(2));

        Assert.Equal("Strip bench\nStripping panel: 29%", report.Text);
    }

    [Fact]
    public static void Text_OtherPieces_WhyEachIsRefusedOrThatItWaits()
    {
        Piece[] inside = [new Piece([Benches.Panel]), Drops.Lump("z", 5, 5), Drops.Lump("beam", 100, 0)];

        var report = BenchReport.Of(Drops.Bench, inside, Benches.Working(2));

        Assert.Equal(["beam is all ferrous; bin it as it is", "z waits its turn"], report.Others);
    }

    [Fact]
    public static void Survey_PanelOnTheBench_TheBenchReportsIt()
    {
        var ship = Benches.Ship();

        var reports = new DropSurvey(Drops.Rules, new TankFarm(), Benches.Working(2))
            .Survey([Benches.At(ship, "panel", 20)]);

        Assert.Equal("Strip bench\nStripping panel: 29%", reports[5].Text);
    }

    [Fact]
    public static void MassOf_TwoStrips_AddsThemUp()
    {
        var stock = new StrippedStock();

        stock.Add([MaterialMass.Of(Streams.Copper, 4), MaterialMass.Of(Streams.Ferrous, 2)]);
        stock.Add([MaterialMass.Of(Streams.Copper, 5)]);

        Assert.Equal(9, stock.MassOf(Streams.Copper));
        Assert.Equal(0, stock.MassOf(Streams.Polymer));
    }
}
