using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

/// <summary>The recovery bay's sign: who lies in it, how they were handled, what the Reserve office pays.</summary>
public sealed class RecoveryReportTests
{
    private const string Hint = "Crew remains only. Move them slowly, never cut or strike them";

    [Fact]
    [Trait("Example", "E9")]
    public static void Text_NothingInIt_SaysEmptyAndHowToBringRemains() =>
        Assert.Equal($"Recovery bay\nEmpty\n{Hint}", Report().Text);

    [Fact]
    [Trait("Example", "E10")]
    public static void Text_NamedRemainsHandledWithCare_NamesThemAndTheFeeAndTheBonus() =>
        Assert.Equal(
            "Recovery bay\nMarit Solheim: identified, handled with care. " +
            "The Reserve office pays 600 credits and a bonus of 400 credits",
            Report(Suits.Alone("suit-1", "Marit Solheim")).Text);

    [Fact]
    [Trait("Example", "E9")]
    public static void Text_UnnamedRemainsThatWereStruck_SaysSoAndPaysLess() =>
        Assert.Equal(
            "Recovery bay\nsuit-1: no name tape, handled roughly. The Reserve office pays 450 credits",
            Report(Suits.Struck("suit-1", null)).Text);

    [Fact]
    [Trait("Example", "E10")]
    public static void Text_NamedRemainsTheLanceCut_NamesThemWithoutABonus() =>
        Assert.Equal(
            "Recovery bay\nTomas Brandl: identified, handled roughly. The Reserve office pays 450 credits",
            Report(Suits.Cut("suit-1", "Tomas Brandl")).Text);

    [Fact]
    [Trait("Example", "E9")]
    public static void Text_AnythingButRemains_IsRefusedByName()
    {
        var joined = new Piece([Suits.Part("suit-2", null), Drops.Part("bunk-2", 30, 0)]);

        var text = Report(Drops.Lump("rock", 5, 0), joined).Text;

        Assert.Contains("rock is not crew remains, so the bay refuses it", text, StringComparison.Ordinal);
        Assert.Contains("is still joined to 1 part", text, StringComparison.Ordinal);
        Assert.DoesNotContain("Empty", text, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Example", "E10")]
    public static void Lots_TwoCrewMembers_OneLotEachInNameOrder()
    {
        var report = Report(Suits.Alone("suit-b", "Tomas Brandl"), Suits.Alone("suit-a", null));

        Assert.Equal(["suit-a", "Tomas Brandl"], report.Lots.Select(lot => lot.Part));
    }

    private static RecoveryReport Report(params Piece[] inside) =>
        RecoveryReport.Of(Drops.Recovery, inside, RecoveryPay.Rule);
}
