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
    public static void Reports_PanelOnTheBench_TheBenchReportsIt()
    {
        var ship = Benches.Ship();

        var reports = Surveys.Of(new TankFarm(), Benches.Working(2), Benches.At(ship, "panel", 20)).Reports;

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

    [Fact]
    [Trait("Example", "E1")]
    public static void Others_PanelStripped_NamesEachComponentWithItsMassAndMaterial()
    {
        var bench = new StripBench(Drops.Rules);
        var ship = new StructureGraph(new PartId("keel"), [Drops.Part("keel", 500, 0), Benches.PortPanel], []);
        var stripped = bench.Step(ship, [Benches.At(ship, "panel-port-1a", 20)], 7);
        var components = stripped!.Graph.Parts.Where(part => part.Id != ship.Keel).Select(part => new Piece([part]));

        var others = BenchReport.Of(Drops.Bench, components.ToList(), bench).Others;

        Assert.Equal(4, others.Count);
        Assert.Single(others, line => line.Contains("48 kg") && line.Contains("light alloy"));
        Assert.Single(others, line => line.Contains("6 kg") && line.Contains("insulation foam"));
        Assert.Single(others, line => line.Contains("4 kg") && line.Contains("copper"));
        Assert.Single(others, line => line.Contains("2 kg") && line.Contains("ferrous"));
    }
}
