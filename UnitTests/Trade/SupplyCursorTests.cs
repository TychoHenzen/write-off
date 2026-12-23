using WriteOff.Core.Survival;
using WriteOff.Core.Trade;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Trade;

public sealed class SupplyCursorTests
{
    private static readonly PriceBoard Board = Trading.Relay.Board(3);

    [Theory]
    [InlineData(CursorStep.Down, 1, 0)]
    [InlineData(CursorStep.Up, 6, 0)]
    [InlineData(CursorStep.Right, 0, 1)]
    [InlineData(CursorStep.Left, 0, 2)]
    public static void Moved_FromTheFirstOption_GoesThatWayAndRound(CursorStep step, int need, int option) =>
        Assert.Equal(new SupplyCursor(need, option), default(SupplyCursor).Moved(step, Board));

    [Fact]
    public static void Moved_ToAnotherNeed_StartsAtItsFirstOption()
    {
        var moved = new SupplyCursor(0, 2).Moved(CursorStep.Down, Board);

        Assert.Equal(new SupplyCursor(1, 0), moved);
    }

    [Fact]
    public static void Chosen_OnAnOption_IsThatOptionOfThatNeed()
    {
        var chosen = new SupplyCursor(0, 2).Chosen(Board);

        Assert.Equal((SupplyKind.Food, FoodGrade.Fresh), (chosen.Supply, chosen.Grade));
    }
}
