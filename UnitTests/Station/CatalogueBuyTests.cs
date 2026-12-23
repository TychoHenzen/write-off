using WriteOff.Core.Survival;
using WriteOff.Core.Trade;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Station;

public sealed class CatalogueBuyTests
{
    private static readonly StationDay Third = Trading.OnDay(Trading.FirstDay(), 3) with { Credits = 700 };
    private static readonly PriceBoard Board = Trading.Relay.Board(3);

    [Fact]
    public static void Buy_OnACallDay_BuildsTheModuleAndTakesItsPrice()
    {
        var bought = Trading.Shelf.Buy(Third, 0);

        Assert.Equal(["water_recycler"], bought.Day.Modules);
        Assert.Equal(Third.Credits - 58, bought.Day.Credits, 6);
        Assert.Equal("Built Water recycler for 58 cr. It runs from tomorrow", bought.Notice);
    }

    [Fact]
    public static void Buy_AModuleTheStationHolds_BuildsNoSecondOne()
    {
        var built = Trading.Shelf.Buy(Third, 0).Day;

        var again = Trading.Shelf.Buy(built, 0);

        Assert.Equal(built, again.Day);
        Assert.Equal("Water recycler is installed already", again.Notice);
    }

    [Fact]
    public static void Buy_WithTooFewCredits_BuildsNothing()
    {
        var poor = Third with { Credits = 57 };

        var bought = Trading.Shelf.Buy(poor, 0);

        Assert.Equal(poor, bought.Day);
        Assert.Equal("Water recycler costs 58 cr and you hold 57 cr", bought.Notice);
    }

    [Fact]
    public static void Buy_OnADayTheTenderDoesNotCall_BuildsNothing()
    {
        var away = Trading.OnDay(Third, 4);

        var bought = Trading.Shelf.Buy(away, 0);

        Assert.Equal(away, bought.Day);
        Assert.Equal(Trading.Tender.Away(away), bought.Notice);
    }

    [Fact]
    public static void Use_AfterBuildingTheRecycler_UsesLessWaterAndMoreSuitStock()
    {
        var built = Trading.Shelf.Buy(Third, 0).Day;

        var use = Trading.Shelf.Use(built);

        Assert.Equal(Trading.Survival.DailyWaterLitres * 0.1, use.DailyWaterLitres, 6);
        Assert.Equal(Trading.Survival.DailySuitKits + 0.1, use.DailySuitKits, 6);
    }

    [Fact]
    public static void Days_AfterBuildingAModule_GrowTheRunway()
    {
        var lean = Third;
        var built = lean with { Modules = [.. Trading.Modules.Modules.Select(module => module.Id)] };

        var before = new Runway(Trading.Shelf.Use(lean)).Days(lean, Board);
        var after = new Runway(Trading.Shelf.Use(built)).Days(built, Board);

        Assert.True(after > before, $"{after} days after building every module, {before} days before");
    }

    [Theory]
    [InlineData(CursorStep.Down, 0, 1)]
    [InlineData(CursorStep.Down, 3, 0)]
    [InlineData(CursorStep.Up, 0, 3)]
    [InlineData(CursorStep.Up, 3, 2)]
    public static void Moved_UpOrDown_GoesRoundTheModulesAndTheShredder(CursorStep step, int from, int to) =>
        Assert.Equal(to, Trading.Shelf.Moved(from, step));

    [Theory]
    [InlineData(CursorStep.Left)]
    [InlineData(CursorStep.Right)]
    public static void Moved_LeftOrRight_StaysOnTheModule(CursorStep step) =>
        Assert.Equal(1, Trading.Shelf.Moved(1, step));
}
