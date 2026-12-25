using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Trade;

/// <summary>The Tender carries crew remains to the Reserve office, which pays the fee and raises morale.</summary>
public sealed class TenderRemainsTests
{
    [Fact]
    [Trait("Example", "E10")]
    public static void Sell_NamedRemainsReturnedWithCare_PaysTheFeeAndTheBonusAndRaisesMorale()
    {
        var third = Trading.OnDay(Trading.FirstDay(), 3);
        var lot = RecoveryPay.Rule.LotOf(Suits.Alone("suit-1", "Marit Solheim"));

        var sale = Trading.Tender.Sell(third, [lot], Trading.Relay.Board(3));

        Assert.Equal(third.Credits + 1000, sale.Day.Credits, 6);
        Assert.Equal(third.Morale + 3, sale.Day.Morale, 6);
        Assert.Contains(
            "Sent Marit Solheim home with care, and the Reserve office paid 1,000 cr. Morale rises by 3",
            sale.Notice,
            StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void Sell_RemainsTheLanceCut_PayLessAndRaiseNoMorale()
    {
        var third = Trading.OnDay(Trading.FirstDay(), 3);
        var lot = RecoveryPay.Rule.LotOf(Suits.Cut("suit-1", "Marit Solheim"));

        var sale = Trading.Tender.Sell(third, [lot], Trading.Relay.Board(3));

        Assert.Equal(third.Credits + 450, sale.Day.Credits, 6);
        Assert.Equal(third.Morale, sale.Day.Morale, 6);
        Assert.Contains("to the Reserve office for 450", sale.Notice, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Example", "E10")]
    public static void Sell_OnADayTheTenderDoesNotCall_KeepsTheMoraleAsItWas()
    {
        var first = Trading.FirstDay();
        var lot = RecoveryPay.Rule.LotOf(Suits.Alone("suit-1", "Marit Solheim"));

        var sale = Trading.Tender.Sell(first, [lot], Trading.Relay.Board(1));

        Assert.Equal(first.Morale, sale.Day.Morale);
        Assert.Equal(first.Credits, sale.Day.Credits);
    }

    [Fact]
    public static void Of_TheTendersCall_NamesTheReserveOfficeAsTheBuyer()
    {
        var lot = RecoveryPay.Rule.LotOf(Suits.Alone("suit-1", "Marit Solheim"));

        var board = Trading.Relay.Board(3);

        Assert.Equal("the Reserve office", board.BuyerNameOf(lot));
        Assert.Equal(1000, board.Worth(lot));
    }
}
