using WriteOff.Core.Materials;
using WriteOff.Core.Sorting;
using WriteOff.Core.Trade;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Trade;

public sealed class MarketTests
{
    private static readonly MarketTunables Rules = Trading.Trade.Market;
    private static readonly Market Market = new(Rules);
    private static readonly StreamSale Flood = new("ferrous", 3, Rules.FloodKilograms);

    [Fact]
    [Trait("Example", "E7")]
    public static void Share_OnTheDayOfAFlood_IsWhatTheFloodTakesOff()
    {
        var share = Market.Share("ferrous", 3, [Flood]);

        Assert.Equal(1 - Rules.FloodDrop, share, 9);
    }

    [Fact]
    [Trait("Example", "E7")]
    public static void Share_EachDayAfterAFlood_ClimbsBackUntilTheRecoveryDaysAreOver()
    {
        var shares = Enumerable.Range(3, Rules.RecoveryDays + 1).Select(day => Market.Share("ferrous", day, [Flood]));

        Assert.Equal(shares.Order(), shares);
        Assert.Equal(shares.Order().Distinct().Count(), Rules.RecoveryDays + 1);
        Assert.Equal(1, shares.Last(), 9);
    }

    [Fact]
    public static void Share_AFloodOfAnotherChannel_LeavesThePriceAlone() =>
        Assert.Equal(1, Market.Share("copper", 3, [Flood]), 9);

    [Fact]
    public static void Share_HalfAFlood_TakesHalfAsMuchOff()
    {
        var half = Flood with { Kilograms = Flood.Kilograms / 2 };

        Assert.Equal(1 - (Rules.FloodDrop / 2), Market.Share("ferrous", 3, [half]), 9);
    }

    [Fact]
    public static void Share_FloodsThatWouldTakeMoreThanThePrice_LeaveTheFloor()
    {
        var share = Market.Share("ferrous", 3, [Flood with { Kilograms = Flood.Kilograms * 10 }]);

        Assert.Equal(Rules.FloorShare, share, 9);
    }

    [Fact]
    public static void Recorded_ASaleOfSeveralLots_IsOneSalePerChannel()
    {
        StockLot[] lots = [new("ferrous", Grade.A, 30), new("ferrous", Grade.B, 12), new("copper", Grade.A, 5)];

        var recorded = Market.Recorded([], 3, lots);

        StreamSale[] expected = [new("copper", 3, 5), new("ferrous", 3, 42)];
        Assert.Equal(expected, recorded.OrderBy(sale => sale.Channel, StringComparer.Ordinal));
    }

    [Fact]
    public static void Recorded_ASaleWhoseRecoveryIsOver_IsForgotten()
    {
        var recorded = Market.Recorded([Flood], Flood.Day + Rules.RecoveryDays, []);

        Assert.Empty(recorded);
    }

    [Fact]
    public static void Recorded_ASaleStillRecovering_IsKept()
    {
        var recorded = Market.Recorded([Flood], Flood.Day + Rules.RecoveryDays - 1, []);

        Assert.Equal([Flood], recorded);
    }
}
