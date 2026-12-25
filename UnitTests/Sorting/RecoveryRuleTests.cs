using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

/// <summary>What the Reserve office pays for crew remains: a fee, less for rough handling, a bonus for care.</summary>
public sealed class RecoveryRuleTests
{
    private const string Name = "Marit Solheim";

    private static readonly RecoveryRule Rule = RecoveryPay.Rule;

    [Fact]
    [Trait("Example", "E9")]
    public static void Pays_UntouchedUnnamedRemains_TheFullFeeAndNoBonus()
    {
        var piece = Suits.Alone("suit", null);

        Assert.Equal(600, Rule.Pays(piece));
        Assert.Equal(0, Rule.Bonus(piece));
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void Fee_RemainsThatTookAHit_ALowerFixedShareOffTheFee() =>
        Assert.Equal(450, Rule.Fee(Suits.Struck("suit", null)));

    [Fact]
    [Trait("Example", "E9")]
    public static void Fee_RemainsTheLanceCut_ALowerFixedShareOffTheFee() =>
        Assert.Equal(450, Rule.Fee(Suits.Cut("suit", null)));

    [Fact]
    [Trait("Example", "E9")]
    public static void Fee_RemainsStruckAndCut_BothSharesOffTheFee() =>
        Assert.Equal(300, Rule.Fee(Suits.StruckAndCut("suit", null)));

    [Fact]
    [Trait("Example", "E10")]
    public static void Pays_NamedRemainsReturnedWithCare_TheFeePlusABonus()
    {
        var piece = Suits.Alone("suit", Name);

        Assert.Equal(600 + 400, Rule.Pays(piece));
        Assert.Equal(400, Rule.Bonus(piece));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    [Trait("Example", "E10")]
    public static void Bonus_NamedRemainsHandledRoughly_NoBonus(bool cut)
    {
        var piece = cut ? Suits.Cut("suit", Name) : Suits.Struck("suit", Name);

        Assert.Equal(0, Rule.Bonus(piece));
        Assert.Equal(450, Rule.Pays(piece));
    }

    [Fact]
    [Trait("Example", "E10")]
    public static void LotOf_NamedRemainsReturnedWithCare_AreOfferedToTheReserveOfficeWithMorale()
    {
        var piece = Suits.Alone("suit", "tomas brandl");

        var lot = Rule.LotOf(piece);

        Assert.Equal(RecoveryRule.Channel, lot.Channel);
        Assert.Equal(1000, lot.Offer);
        Assert.Equal("the Reserve office", lot.Buyer);
        Assert.Equal("Tomas Brandl", lot.Part);
        Assert.Equal(3, lot.Morale);
        Assert.Equal(piece.Mass, lot.Kilograms);
    }

    [Fact]
    [Trait("Example", "E10")]
    public static void LotOf_UnnamedRemains_AreKeptUnderTheirPartNameAndRaiseNoMorale()
    {
        var lot = Rule.LotOf(Suits.Alone("suit-7", null));

        Assert.Equal("suit-7", lot.Part);
        Assert.Equal(0, lot.Morale);
    }

    [Fact]
    public static void Problems_ShippedValues_None() => Assert.Empty(Rule.Problems());

    [Theory]
    [InlineData(0)]
    [InlineData(0.6)]
    public static void Problems_RoughShareOutsideZeroToAHalf_NamesIt(double share) =>
        Assert.Equal(
            [$"recovery_bay.rough_share must be 0 to 0.5: {share}"],
            (Rule with { RoughShare = share }).Problems());
}
