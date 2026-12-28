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

    [Fact]
    [Trait("Example", "E11")]
    public static void Lots_ReactorCoreInLocker_AreSoldToChosenBuyer()
    {
        var report = Report(Drops.At(Core, 36));
        var handlerLot = Assert.Single(ReportStock.Of([report], HazmatBuyer.LicensedHandler));
        var brokerLot = Assert.Single(ReportStock.Of([report], HazmatBuyer.Broker));

        Assert.Equal(600, handlerLot.Offer);
        Assert.Equal("the licensed handler", handlerLot.Buyer);
        Assert.Equal(900, brokerLot.Offer);
        Assert.Equal("the broker", brokerLot.Buyer);

        var day = Trading.OnDay(Trading.FirstDay(), 3);
        var handlerSale = Trading.Tender.Sell(day, [handlerLot], Trading.Relay.Board(3));
        Assert.Equal(day.Credits + 600, handlerSale.Day.Credits);
        Assert.Contains("to the licensed handler", handlerSale.Notice, StringComparison.Ordinal);

        var brokerSale = Trading.Tender.Sell(day, [brokerLot], Trading.Relay.Board(3));
        Assert.Equal(day.Credits + 900, brokerSale.Day.Credits);
        Assert.Contains("to the broker", brokerSale.Notice, StringComparison.Ordinal);

        var sold = Trading.Tender.Sell(handlerSale.Day, [], Trading.Relay.Board(3, handlerSale.Day.Sales));
        Assert.Equal(handlerSale.Day.Credits, sold.Day.Credits);
        Assert.Contains("no sorted stock", sold.Notice, StringComparison.OrdinalIgnoreCase);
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
