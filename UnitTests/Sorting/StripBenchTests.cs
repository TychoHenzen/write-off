using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

/// <summary>The bench of <see cref="Drops"/>, at x 20: 1 s to set up, then 10 kg a second.</summary>
public sealed class StripBenchTests
{
    [Fact]
    public static void Step_NothingInTheBox_IdleAndNoChange()
    {
        var bench = new StripBench(Drops.Rules);
        var ship = Benches.Ship();

        Assert.Null(bench.Step(ship, [Benches.At(ship, "panel", 4)], 10));
        Assert.Null(bench.Work);
    }

    [Fact]
    public static void Step_PanelInTheBox_WorksOnIt()
    {
        var work = Benches.Working(2).Work;

        Assert.Equal(new PartId("panel"), work?.Part);
        Assert.Equal(2, work?.Seconds);
        Assert.Equal(7, work?.Needed);
        Assert.Equal(2f / 7, work?.Fraction);
    }

    [Fact]
    public static void Step_LongEnough_StripsThePanelIntoTheBins()
    {
        var bench = new StripBench(Drops.Rules);
        var ship = Benches.Ship();

        var stripped = bench.Step(ship, [Benches.At(ship, "panel", 20)], 7);

        Assert.False(stripped?.Graph.Has(Benches.Panel.Id));
        Assert.Equal(12, bench.Stock.MassOf(Streams.Ferrous));
        Assert.Equal(48, bench.Stock.MassOf(Streams.LightAlloy));
        Assert.Null(bench.Work);
    }

    [Fact]
    public static void Step_TwoSteps_TheWorkAddsUp()
    {
        var bench = Benches.Working(3);
        var ship = Benches.Ship();

        Assert.NotNull(bench.Step(ship, [Benches.At(ship, "panel", 20)], 4));
    }
}
