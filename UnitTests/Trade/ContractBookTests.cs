using WriteOff.Core.Materials;
using WriteOff.Core.Survival;
using WriteOff.Core.Trade;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Trade;

public sealed class ContractBookTests
{
    private static readonly ContractBook Book = new(Trading.Trade);

    private static StationDay On(int day) => Trading.OnDay(Trading.FirstDay(), day);

    private static StationDay Trusted(int day) =>
        On(day) with { Standing = [new BuyerStanding("Smelter", 1), new BuyerStanding("Foundry co-op", 1)] };

    [Fact]
    [Trait("Example", "E6")]
    public static void Open_OnTheFirstCall_OffersGradeALightAlloyForSixDays()
    {
        var offer = Assert.Single(Book.Open(On(3)));

        Assert.Equal("light_alloy", offer.Terms.Channel);
        Assert.Equal(Grade.A, offer.Terms.Grade);
        Assert.Equal(200, offer.Terms.Kilograms);
        Assert.Equal(3 + 6, offer.Deadline);
    }

    [Fact]
    [Trait("Example", "E6")]
    public static void Open_TheOfferedPrice_BeatsWhatTheBuyerPaysOnAnyDayItStands()
    {
        var offer = Book.Open(On(3))[0];

        var market = Enumerable.Range(3, 7).Select(day => Trading.Relay.Board(day).Worth(offer.Asked));

        Assert.All(market, worth => Assert.True(offer.Pays > worth, $"{offer.Pays} cr does not beat {worth} cr"));
    }

    [Fact]
    [Trait("Example", "E6")]
    public static void Open_OnADayTheOfferHasStoodForSixDays_StillHoldsIt()
    {
        Assert.Equal(3, Book.Open(On(9)).Single(offer => offer.Day == 3).Day);
    }

    [Fact]
    [Trait("Example", "E6")]
    public static void Open_TheDayAfterTheDeadline_HoldsOnlyTheNewerOffers()
    {
        var open = Book.Open(On(10));

        Assert.DoesNotContain(open, offer => offer.Day == 3);
    }

    [Fact]
    public static void Open_OnADayWithNoCallAndNoOfferStanding_HoldsNothing() => Assert.Empty(Book.Open(On(2)));

    [Fact]
    public static void Open_AFilledOffer_IsGone()
    {
        var filled = On(5) with { FilledOffers = [3] };

        Assert.Empty(Book.Open(filled));
    }

    [Fact]
    public static void Open_TheKindsOfOffer_TakeTurnsAtEachCall()
    {
        var channels = new[] { 3, 6, 9, 12 }.Select(day => Book.Open(Trusted(day)).Single(offer => offer.Day == day));

        string[] expected = ["light_alloy", "copper", "ferrous", "light_alloy"];
        Assert.Equal(expected, channels.Select(offer => offer.Terms.Channel));
    }
}
