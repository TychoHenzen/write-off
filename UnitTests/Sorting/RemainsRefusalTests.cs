using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

/// <summary>The chutes and benches refuse crew remains, and only the recovery bay counts them as stock.</summary>
public sealed class RemainsRefusalTests
{
    [Fact]
    [Trait("Example", "E9")]
    public static void Reports_RemainsInTheMixedChute_AreNotCountedAndTheSignSaysWhereTheyBelong()
    {
        var survey = Survey(Drops.At(Suits.Alone("suit-1", null), 12), Drops.At(Drops.Lump("rock", 5, 0), 12));

        var chute = Assert.IsType<ChuteReport>(survey.Reports[3]);

        Assert.Equal(1, chute.Count);
        Assert.Contains(
            "suit-1 holds crew remains, which only the recovery bay takes",
            chute.SignWith(Stockroom.Empty),
            StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void ForSale_RemainsInAChuteTheRackAndABin_AreNotStock()
    {
        var survey = Survey(
            Drops.At(Suits.Alone("suit-1", null), 12),
            Drops.At(Suits.Alone("suit-2", null), 8),
            Drops.At(Suits.Alone("suit-3", null), 0));

        Assert.Empty(survey.ForSale());
        Assert.Empty(ReportStock.Of(survey.Reports));
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void Reports_RemainsOnTheStripBenchOrInTheHopper_AreNeverWorkedOn()
    {
        var survey = Survey(Drops.At(Suits.Alone("suit-1", null), 20), Drops.At(Suits.Alone("suit-2", null), 28));

        Assert.Empty(survey.OnBench());
        Assert.Empty(survey.InHopper());
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void ForSale_RemainsInTheRecoveryBay_AreItsStockAtTheReservesFee()
    {
        var survey = Survey(Drops.At(Suits.Alone("suit-1", "Marit Solheim"), 32));

        var lot = Assert.Single(ReportStock.Of(survey.Reports));

        Assert.Equal(["suit-1"], survey.ForSale().Select(piece => piece.Name));
        Assert.Equal(RecoveryRule.Channel, lot.Channel);
        Assert.Equal(1000, lot.Offer);
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void ForSale_ARockInTheRecoveryBay_IsNotStock()
    {
        var survey = Survey(Drops.At(Drops.Lump("rock", 5, 0), 32));

        Assert.Empty(survey.ForSale());
        Assert.Empty(ReportStock.Of(survey.Reports));
    }

    [Fact]
    public static void ChannelOf_TheRecoveryBay_IsTheRemainsChannel() =>
        Assert.Equal(RecoveryRule.Channel, ReportStock.ChannelOf(Drops.Recovery));

    private static DropSurvey Survey(params LoosePiece[] loose)
    {
        var survey = new DropSurvey(
            Drops.WithRecovery,
            Pricing.List,
            new Stations(new TankFarm(), new StripBench(Drops.WithRecovery)) { Hazmat = Trading.Trade.Hazmat });
        foreach (var entry in loose)
        {
            survey.Note(entry);
        }

        return survey;
    }
}
