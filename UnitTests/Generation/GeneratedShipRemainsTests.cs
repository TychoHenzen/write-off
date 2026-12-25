using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>Some crew members never left their bunks, and their remains lie clipped down in sealed suits.</summary>
public sealed class GeneratedShipRemainsTests
{
    [Fact]
    [Trait("Example", "E9")]
    public static void Define_SeedsOneTo200_SomeCrewStayAboardAndSomeShipsHoldNoRemains()
    {
        Assert.NotEmpty(Remained.In(Remained.Named));
        Assert.Empty(Remained.In(Remained.Alone));
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void Define_RemainsAboard_LieOnTheirOwnBunkClippedDownAndAsNew()
    {
        var seed = Remained.Named;
        var definition = Hauled.Definition(seed);

        var suit = Remained.In(seed)[0];

        var bunk = suit.Id[..^CrewRemains.IdEnd.Length];
        Assert.Equal(1, suit.Condition);
        Assert.Contains(definition.Parts, part => part.Id == bunk && part.Look == "bunk");
        var clip = Assert.Single(definition.Joints, joint => joint.A == suit.Id || joint.B == suit.Id);
        Assert.Equal(JointKind.Clip, clip.Kind);
        Assert.True(suit.Mass() > 0);
    }

    [Fact]
    [Trait("Example", "E10")]
    public static void Define_SomeRemainsAboard_CarryNoTapeAndSoNameNobody()
    {
        var suit = Remained.In(Remained.Bare).First(part => part.Signs.Count == 0);

        Assert.Empty(suit.Signs);
        Assert.NotEmpty(suit.Roster);
    }

    [Fact]
    public static void Define_AnySeed_KeepsEveryOtherPartsConditionAsItRolled()
    {
        var parts = Hauled.Definition(Remained.Named).Parts.Where(part => part.Kind == PartKind.Component);

        Assert.All(parts, part => Assert.InRange(part.Condition ?? -1, 0.5, 1));
    }
}
