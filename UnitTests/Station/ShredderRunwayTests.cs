using WriteOff.Core.Survival;
using WriteOff.Core.Trade;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Station;

public sealed class ShredderRunwayTests
{
    private const int Shredder = 3;

    private static readonly StationDay Third = Trading.OnDay(Trading.FirstDay(), 3) with { Credits = 1000 };
    private static readonly PriceBoard Board = Trading.Relay.Board(3);

    [Fact]
    [Trait("Example", "E3")]
    public static void Days_ABuiltShredderThatIsOn_LeavesTheRunwayShorterThanWhenItIsOff()
    {
        var built = Trading.Shelf.Buy(Third, Shredder).Day with { Credits = 600 };
        var off = built with { ShredderOn = false };

        var running = new Runway(Trading.Shelf.Use(built)).Days(built, Board);
        var idle = new Runway(Trading.Shelf.Use(off)).Days(off, Board);

        Assert.True(running < idle, $"{running} days with the shredder on, {idle} days with it off");
    }

    [Fact]
    public static void Use_AShredderSwitchedOff_UsesNoMorePowerThanWithoutOne()
    {
        var off = Trading.Shelf.Buy(Third, Shredder).Day with { ShredderOn = false };

        Assert.Equal(Trading.Survival, Trading.Shelf.Use(off));
    }
}
