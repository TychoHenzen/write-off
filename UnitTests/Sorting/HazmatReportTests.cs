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
    [InlineData(HazmatBuyer.Handler, 600, "the licensed handler")]
    [InlineData(HazmatBuyer.Broker, 900, "the broker")]
    [Trait("Example", "E11")]
    public static void Lots_ReactorCoreInLocker_PaysTheSelectedBuyer(HazmatBuyer buyer, double offer, string name)
    {
        var lot = Assert.Single(ReportStock.Of([Report(Drops.At(Core, 36))], buyer));

        Assert.Equal(HazmatTerms.Channel, lot.Channel);
        Assert.Equal(offer, lot.Offer);
        Assert.Equal(name, lot.Buyer);
        var sale = Trading.Tender.Sell(Trading.OnDay(Trading.FirstDay(), 3), [lot], Trading.Relay.Board(3));
        Assert.Equal(Trading.FirstDay().Credits + offer, sale.Day.Credits);
        Assert.Contains($"to {name}", sale.Notice, StringComparison.Ordinal);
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
