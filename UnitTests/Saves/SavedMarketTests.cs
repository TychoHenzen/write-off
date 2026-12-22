using System.Text.Json.Nodes;
using WriteOff.Core.Saves;
using WriteOff.Core.Survival;
using WriteOff.Core.Trade;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Saves;

public sealed class SavedMarketTests
{
    [Fact]
    public static void Read_ADayWithFloodsAndFilledOffers_KeepsThemAll()
    {
        var day = Trading.FirstDay() with { Sales = [new StreamSale("ferrous", 3, 20_000)], FilledOffers = [3, 6] };

        var read = SaveJson.Read<StationDay>(SaveJson.Write(day), "test");

        Assert.Equal(day.Sales, read.Sales);
        Assert.Equal(day.FilledOffers, read.FilledOffers);
    }

    [Fact]
    public static void Read_ADayWithBuyerStanding_KeepsIt()
    {
        var day = Trading.FirstDay() with { Standing = [new BuyerStanding("Smelter", 2)] };

        var read = SaveJson.Read<StationDay>(SaveJson.Write(day), "test");

        Assert.Equal(day.Standing, read.Standing);
    }

    [Fact]
    public static void Read_ADayFromBeforeFloodsAndOffers_HasNoneOfThem()
    {
        var json = JsonNode.Parse(SaveJson.Write(Trading.FirstDay()))!.AsObject();
        json.Remove("Sales");
        json.Remove("FilledOffers");
        json.Remove("Standing");

        var read = SaveJson.Read<StationDay>(json.ToJsonString(), "old");

        Assert.Empty(read.Sales);
        Assert.Empty(read.FilledOffers);
        Assert.Empty(read.Standing);
    }
}
