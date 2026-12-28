using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

public sealed class HazmatReportTests
{
    private static readonly Piece Core = new([Drops.Part("reactor-core", 100, 0) with { Look = "reactor-core" }]);

    [Fact]
    [Trait("Example", "E11")]
    public static void Text_ReactorCoreInLocker_ShowsHandlerBountyAndHigherBrokerOffer()
    {
        var report = Report(Drops.At(Core, 36));

        Assert.Equal(
            "Hazmat locker\nreactor-core: reactor core\n" +
            "licensed handler offers a bounty of 600 credits\n" +
            "broker offers 900 credits\nno questions asked",
            report.Text);
    }

    [Theory]
    [InlineData(false, HazmatBuyer.LicensedHandler)]
    [InlineData(false, HazmatBuyer.Broker)]
    [InlineData(true, HazmatBuyer.LicensedHandler)]
    [InlineData(true, HazmatBuyer.Broker)]
    [Trait("Example", "E11")]
    public static void Sale_ReactorCoreInLockerOrStore_PaysTheSelectedBuyerOnce(bool stored, HazmatBuyer buyer)
    {
        var lot = Assert.Single(ReportStock.Of([Report(Drops.At(Core, 36))]));

        Assert.Equal(HazmatTerms.Channel, lot.Channel);
        Assert.Equal(600, lot.Offer);
        Assert.Equal("the licensed handler", lot.Buyer);
        var today = Trading.OnDay(Trading.FirstDay(), 3);
        StockLot[] inBay = stored ? [] : [lot];
        if (stored)
        {
            today = today.Stowed([lot]);
        }

        var saleStock = Trading.Tender.HazmatForBuyer(today.Stock.Plus(inBay), buyer);
        var sale = Trading.Tender.Sell(
            today with { Stock = Stockroom.Empty }, saleStock.Lots, Trading.Relay.Board(3));
        var offer = buyer == HazmatBuyer.Broker
            ? Trading.Trade.Hazmat.BrokerOffer
            : Trading.Trade.Hazmat.HandlerBountyCredits;
        var name = buyer == HazmatBuyer.Broker ? "the broker" : "the licensed handler";

        Assert.Equal(today.Credits + offer, sale.Day.Credits);
        Assert.Contains($"to {name} for {offer:0.#} cr", sale.Notice, StringComparison.Ordinal);
    }

    private static DropSurvey Survey(params LoosePiece[] loose)
    {
        var rules = Drops.WithHazmat;
        var stations = new Stations(new TankFarm(), new StripBench(rules)) { Hazmat = Trading.Trade.Hazmat };
        var survey = new DropSurvey(rules, Pricing.List, stations);
        foreach (var piece in loose)
        {
            survey.Note(piece);
        }

        return survey;
    }

    private static HazmatReport Report(params LoosePiece[] loose) =>
        Assert.IsType<HazmatReport>(
            Survey(loose).Reports.Single(report => report.Point.Kind == DropKind.HazmatLocker));
}
