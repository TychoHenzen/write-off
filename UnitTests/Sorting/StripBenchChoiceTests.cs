using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

/// <summary>Which part the bench of <see cref="Drops"/> works on as parts come and go.</summary>
public sealed class StripBenchChoiceTests
{
    private static readonly Part Bracket = Drops.Part("bracket", 5, 5);

    [Fact]
    public static void Step_PanelLeavesTheBox_TheWorkIsLost()
    {
        var bench = Benches.Working(3);
        var ship = Benches.Ship();
        bench.Step(ship, [Benches.At(ship, "panel", 12)], 1);

        bench.Step(ship, [Benches.At(ship, "panel", 20)], 1);

        Assert.Equal(1, bench.Work?.Seconds);
    }

    [Fact]
    public static void Step_PanelLeavesWhileAnotherIsIn_StartsTheOtherFromNothing()
    {
        var bench = Benches.Working(3);
        var ship = Benches.Ship(Bracket);

        bench.Step(ship, [Benches.At(ship, "panel", 12), Benches.At(ship, "bracket", 20)], 1);

        Assert.Equal("bracket", bench.Work?.Part.Value);
        Assert.Equal(1, bench.Work?.Seconds);
    }

    [Fact]
    public static void Step_TwoPartsArrive_StartsOnTheFirstByName()
    {
        var bench = new StripBench(Drops.Rules);
        var ship = Benches.Ship(Bracket);

        bench.Step(ship, [Benches.At(ship, "panel", 20), Benches.At(ship, "bracket", 20)], 1);

        Assert.Equal("bracket", bench.Work?.Part.Value);
    }

    [Fact]
    public static void Step_AnotherPartArrives_KeepsAtTheFirst()
    {
        var bench = Benches.Working(1);
        var ship = Benches.Ship(Bracket);

        bench.Step(ship, [Benches.At(ship, "bracket", 20), Benches.At(ship, "panel", 20)], 1);

        Assert.Equal("panel", bench.Work?.Part.Value);
        Assert.Equal(2, bench.Work?.Seconds);
    }
}
