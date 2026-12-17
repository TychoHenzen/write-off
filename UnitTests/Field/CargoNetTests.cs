using WriteOff.Core.Field;
using WriteOff.Core.Materials;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;
namespace WriteOff.UnitTests.Field;
public sealed class CargoNetTests
{
    private static readonly StripPart Part = new("pump", 100, 50, new StockLot("parts", null, 100));
    private static readonly StripPart Plate = new("roof", 391, 391, new StockLot("light_alloy", Grade.A, 391));

    [Fact]
    public static void Load_APartThatFits_HoldsItAndCountsItsMass()
    {
        var net = new CargoNet(FieldWrecks.Field);

        net.Load(Part);

        Assert.Equal(100, net.Mass);
        Assert.Equal("Net 100 of 800 kg", net.Readout);
    }

    [Fact]
    public static void Load_MoreThanTheNetHolds_Fails()
    {
        var net = new CargoNet(FieldWrecks.Field);
        net.Load(Plate);
        net.Load(Plate);

        Assert.Throws<InvalidOperationException>(() => net.Load(Plate));
    }

    [Fact]
    [Trait("Example", "E18")]
    public static void Unload_PartsAndPlates_BecomeStockForTheRackAndTheBins()
    {
        var net = new CargoNet(FieldWrecks.Field);
        net.Load(Part);
        net.Load(Plate);

        var lots = net.Unload();

        Assert.Equal([new StockLot("parts", null, 100), new StockLot("light_alloy", Grade.A, 391)], lots);
        Assert.Empty(net.Held);
        Assert.Equal(0, net.Mass);
    }

    [Fact]
    public static void Of_PlateOfAWreck_IsStockOfItsMaterialAndGrade()
    {
        var net = new CargoNet(FieldWrecks.Field with { NetCapacity = 1_000_000 });
        var strip = FieldWrecks.Of(2);

        while (strip.Left > 0)
        {
            strip.Hold(FieldWrecks.CutSeconds, net);
        }

        var lots = net.Unload();
        Assert.Contains(lots, lot => lot.Channel == "parts");
        Assert.Contains(lots, lot => lot is { Channel: "light_alloy", Grade: Grade.A });
    }
}
