using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Ships;

/// <summary>
/// How the player's tools treat the remains of a generated ship, and what the Reserve office pays for each way: a
/// gentle pull keeps the full fee, a hit or the lance lowers it.
/// </summary>
public sealed class RemainsHandlingTests
{
    private static readonly StructureGraph Ship = Hauled.Graph(Remained.Named);

    private static readonly Part Suit = Remained.First(Ship);

    private static readonly RecoveryRule Rule = RecoveryPay.Rule;

    [Fact]
    [Trait("Example", "E9")]
    public static void Fee_RemainsUnclippedWithTheDriver_TheFullFee()
    {
        var freed = Severing.Sever(Ship, Clip().Id, 0).Graph;

        Assert.Equal(600, Rule.Fee(Piece(freed)));
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void Hit_ASoftKnockOnRemains_CostsThemNothing() =>
        Assert.Null(Knocking.Hit(Ship, [Worn.Hit(1, Suit.Id.Value)], Worn.Knocks));

    [Fact]
    [Trait("Example", "E9")]
    public static void Fee_RemainsStruckAtSpeed_ALowerFixedShareOffTheFee()
    {
        var struck = Knocking.Hit(Ship, [Worn.Hit(5000, Suit.Id.Value)], Worn.Knocks)!.Graph;

        Assert.Equal(450, Rule.Fee(Piece(struck)));
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void Fee_RemainsCutFreeWithTheLance_ALowerFixedShareOffTheFee()
    {
        var cut = Severing.Sever(Ship, Clip().Id, 1).Graph;

        Assert.Equal(450, Rule.Fee(Piece(cut)));
    }

    [Fact]
    [Trait("Example", "E10")]
    public static void Pays_TapedRemainsUnclippedWithCare_TheFeePlusTheBonus()
    {
        var graph = Hauled.Graph(Remained.Named);
        var taped = graph.Parts.First(part => Remains.Is(part) && part.Signs.Count > 0);
        var clip = graph.Joints.Single(joint => joint.Holds(taped.Id));

        var freed = Severing.Sever(graph, clip.Id, 0).Graph;

        Assert.Equal(1000, Rule.Pays(new Piece([freed.Part(taped.Id)])));
    }

    private static Joint Clip() => Ship.Joints.Single(joint => joint.Holds(Suit.Id));

    private static Piece Piece(StructureGraph graph) => new([graph.Part(Suit.Id)]);
}
