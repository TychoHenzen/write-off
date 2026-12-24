using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Ships;

/// <summary>Crew remains are named by the tape on the suit, matched to the ship's crew roster.</summary>
public sealed class RemainsTests
{
    [Theory]
    [InlineData("Marit Solheim")]
    [InlineData("MARIT SOLHEIM")]
    [InlineData("  Marit Solheim ")]
    [Trait("Example", "E10")]
    public static void NameOf_TapeOnTheRoster_GivesTheRostersSpelling(string tape) =>
        Assert.Equal("Marit Solheim", Remains.NameOf(Suits.Part("suit", tape)));

    [Theory]
    [InlineData(null)]
    [InlineData("Ghost Writer")]
    [Trait("Example", "E10")]
    public static void NameOf_NoTapeOrANameNobodyOnTheRosterHas_IsNull(string? tape) =>
        Assert.Null(Remains.NameOf(Suits.Part("suit", tape)));

    [Fact]
    public static void In_SuitJoinedToABunk_IsRemainsButNotAlone()
    {
        var joined = new Piece([Suits.Part("suit", null), Drops.Part("bunk", 30, 0)]);

        Assert.True(Remains.In(joined));
        Assert.False(Remains.Alone(joined));
        Assert.True(Remains.Alone(Suits.Alone("suit", null)));
    }

    [Fact]
    public static void In_AnyOtherPart_IsNotRemains() => Assert.False(Remains.In(Drops.Lump("rock", 5, 0)));

    [Fact]
    public static void IsStruck_AHardKnock_WearsTheSuitDown()
    {
        Assert.False(Remains.IsStruck(Suits.Part("suit", null)));
        Assert.True(Remains.IsStruck(Suits.Part("suit", null) with { Condition = 0.9 }));
    }

    [Fact]
    public static void IsCut_SlagOfTheLance_MarksTheSuit()
    {
        Assert.False(Remains.IsCut(Suits.Part("suit", null)));
        Assert.True(Remains.IsCut(Suits.Part("suit", null) with { Slag = 0.1 }));
    }
}
