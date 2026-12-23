using WriteOff.Core.Survival;
using WriteOff.Core.Trade;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Trade;

public sealed class ContractNewsTests
{
    private static readonly ContractBook Book = new(Trading.Trade);

    private static StationDay On(int day) => Trading.OnDay(Trading.FirstDay(), day);

    [Fact]
    [Trait("Example", "E6")]
    public static void Lines_AnOpenOffer_TellsWhatItAsksPaysAndWhen()
    {
        var lines = Book.Lines(On(3));

        Assert.Contains("Offer: 200 kg of light alloy, grade A for", lines, StringComparison.Ordinal);
        Assert.Contains("by day 9", lines, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Example", "E6")]
    public static void Lapsed_TheDayAfterTheDeadline_SaysTheOfferLapsedAndCostNothing()
    {
        var news = Book.Lapsed(On(10));

        Assert.Contains("200 kg of light alloy, grade A", news, StringComparison.Ordinal);
        Assert.Contains("has lapsed. It cost you nothing", news, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(3)]
    [InlineData(9)]
    [InlineData(11)]
    public static void Lapsed_AnyOtherDay_SaysNothingOfTheFirstOffer(int day) =>
        Assert.DoesNotContain("light alloy", Book.Lapsed(On(day)), StringComparison.Ordinal);

    [Fact]
    public static void Lapsed_AFilledOffer_SaysNothing() =>
        Assert.Equal(string.Empty, Book.Lapsed(On(10) with { FilledOffers = [3] }));
}
