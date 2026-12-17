using WriteOff.UnitTests.Support;
using Xunit;
namespace WriteOff.UnitTests.Trade;
public sealed class TenderCallTests
{
    [Theory]
    [Trait("Example", "E16")]
    [InlineData(3)]
    [InlineData(6)]
    [InlineData(9)]
    public static void Calls_EveryThirdDayFromTheThird_IsTrue(int day) => Assert.True(Trading.Tender.Calls(day));

    [Theory]
    [Trait("Example", "E16")]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(4)]
    [InlineData(5)]
    public static void Calls_OtherDays_IsFalse(int day) => Assert.False(Trading.Tender.Calls(day));

    [Theory]
    [InlineData(1, 3)]
    [InlineData(3, 3)]
    [InlineData(4, 6)]
    [InlineData(6, 6)]
    [InlineData(7, 9)]
    public static void NextCall_FromADay_IsTheFirstCallOnOrAfterIt(int day, int expected) =>
        Assert.Equal(expected, Trading.Trade.NextCall(day));
}
