using WriteOff.Core.Materials;
using WriteOff.Core.Sorting;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

public sealed class StockroomTakingTests
{
    private static readonly Stockroom Room = Stockroom.Empty.Plus(
    [
        new StockLot("copper", Grade.A, 80),
        new StockLot("copper", Grade.B, 30),
        new StockLot("parts", null, 5, "valve"),
    ]);

    [Theory]
    [InlineData("copper", Grade.A, 80)]
    [InlineData("copper", Grade.A, 10)]
    [InlineData("copper", Grade.B, 30)]
    public static void Holds_AGradeOfAChannelWithEnough_IsTrue(string channel, Grade grade, double kilograms) =>
        Assert.True(Room.Holds(new StockLot(channel, grade, kilograms)));

    [Theory]
    [InlineData("copper", Grade.A, 80.5)]
    [InlineData("copper", Grade.C, 1)]
    [InlineData("ferrous", Grade.A, 1)]
    [InlineData("parts", null, 1)]
    public static void Holds_ALotWithTooLittleOrNone_IsFalse(string channel, Grade? grade, double kilograms) =>
        Assert.False(Room.Holds(new StockLot(channel, grade, kilograms)));

    [Fact]
    public static void Without_SomeOfALot_LeavesTheRest()
    {
        var left = Room.Without(new StockLot("copper", Grade.A, 30));

        Assert.Equal(50, left.Lots.Single(lot => lot.Grade == Grade.A).Kilograms);
        Assert.Equal(30, left.Lots.Single(lot => lot.Grade == Grade.B).Kilograms);
    }

    [Fact]
    public static void Without_AWholeLot_DropsIt()
    {
        var left = Room.Without(new StockLot("copper", Grade.A, 80));

        Assert.DoesNotContain(left.Lots, lot => lot.Grade == Grade.A);
        Assert.Contains(left.Lots, lot => lot.Part == "valve");
    }
}
