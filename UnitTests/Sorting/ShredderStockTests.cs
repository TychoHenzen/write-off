using WriteOff.Core.Sorting;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

public sealed class ShredderStockTests
{
    [Fact]
    public static void Of_ABinNothingWasSentTo_IsEmpty() => Assert.Equal(default, new ShredderStock().Of("ferrous"));

    [Fact]
    public static void Add_TwoBatches_AddsEachBinsLots()
    {
        var stock = new ShredderStock();

        stock.Add([new("ferrous", new(10, 1)), new("light_alloy", new(5, 1))]);
        stock.Add([new("ferrous", new(20, 2))]);

        Assert.Equal(new ShreddedLot(30, 3), stock.Of("ferrous"));
        Assert.Equal(new ShreddedLot(5, 1), stock.Of("light_alloy"));
    }

    [Fact]
    public static void Contents_SeveralBins_ListsThemInMaterialOrder()
    {
        var stock = new ShredderStock();
        stock.Add([new("light_alloy", new(5, 1)), new("ferrous", new(10, 1))]);

        Assert.Equal(["ferrous", "light_alloy"], stock.Contents.Select(bin => bin.MaterialId));
    }
}
