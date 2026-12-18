using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>
/// Example E12 on the pump the bay shows, which is the pump of the generated hauler of seed 1 and not the pump of the
/// hand-built hauler. That hauler arrives with it at 87%, so the example's numbers hold once the debug input
/// <c>dev_pump_arrival_condition</c> sets the 80% the example starts from.
/// </summary>
public sealed class GeneratedPumpTearTests
{
    private const string Pump = "reactor4-pump-2";

    private static readonly StructureGraph Arrived = Worn.At(Hauled.Graph(1), Pump, 0.8);

    [Fact]
    [Trait("Example", "E12")]
    public static void Panel_PumpOfSeedOneAtArrivalCondition_ReadsTheExamplesPartAndScrapValue()
    {
        var line = Shipped.Panel(Arrived, Pump)[^1];

        Assert.Equal("Part value 372 credits at 80% condition, scrap value 155 credits", line);
        Assert.Equal(2, Arrived.JointsOf(new PartId(Pump)).Count);
    }

    [Fact]
    [Trait("Example", "E12")]
    public static void Pull_PumpOfSeedOneForTwoSeconds_TearsBothBoltsOutAndLeavesFortyPercent()
    {
        var freed = Pulls.On(Arrived, Pump, 2);

        Assert.Empty(freed.JointsOf(new PartId(Pump)));
        Assert.Equal(
            "Part value 178 credits at 40% condition, scrap value 148 credits",
            Shipped.Panel(freed, Pump)[^1]);
    }

    [Fact]
    [Trait("Example", "E12")]
    public static void Panel_PumpOfSeedOneAsTheHaulerArrives_ReadsEightySevenPercent()
    {
        var line = Shipped.Panel(Hauled.Graph(1), Pump)[^1];

        Assert.Equal("Part value 405 credits at 87% condition, scrap value 155 credits", line);
    }
}
