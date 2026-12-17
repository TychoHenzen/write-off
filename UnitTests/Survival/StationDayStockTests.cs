using WriteOff.Core.Materials;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Survival;

public sealed class StationDayStockTests
{
    [Fact]
    [Trait("Example", "E18")]
    public static void Stowed_LotsFromTheNetAndTheBins_JoinTheStockAlreadyHeld()
    {
        var today = Trading.FirstDay().Stowed([Trading.Ferrous(Grade.A, 100)]);

        var stowed = today.Stowed([Trading.Ferrous(Grade.A, 50), new StockLot("parts", null, 140)]);

        Assert.Equal(290, stowed.Stock.Lots.Sum(lot => lot.Kilograms));
        Assert.Equal(150, stowed.Stock.Lots.Single(lot => lot.Channel == "ferrous").Kilograms);
    }

    [Fact]
    public static void Stowed_NoLots_LeavesTheStockEmpty()
    {
        var stowed = Trading.FirstDay().Stowed([]);

        Assert.True(stowed.Stock.IsEmpty);
    }

    [Fact]
    [Trait("Example", "E16")]
    public static void Flown_AFlightsFuel_IsTakenOffTheStoredFuel()
    {
        var today = Trading.FirstDay();

        var flown = today.Flown(30);

        Assert.Equal(today.Stored.FuelKg - 30, flown.Stored.FuelKg);
    }

    [Fact]
    public static void Flown_MoreThanIsStored_EmptiesTheFuelStore()
    {
        var flown = Trading.FirstDay().Flown(1_000_000);

        Assert.Equal(0, flown.Stored.FuelKg);
    }
}
