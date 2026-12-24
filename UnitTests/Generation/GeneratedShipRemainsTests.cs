using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>Each ship has a crew roster of names, and some crew members never left their bunks.</summary>
public sealed class GeneratedShipRemainsTests
{
    [Fact]
    [Trait("Example", "E10")]
    public static void Ship_AnySeed_HasOneDistinctNamePerCrewMemberOnItsRoster()
    {
        var wrong = Enumerable.Range(1, 60).Select(Hauled.Ship)
            .Where(ship => ship.Roster.Distinct().Count() != ship.Roster.Count || ship.Roster.Count < 1)
            .Select(ship => ship.Seed);

        Assert.Empty(wrong);
        Assert.Equal(Hauled.Ship(7).Roster, Hauled.Ship(7).Roster);
    }

    [Fact]
    [Trait("Example", "E10")]
    public static void Documents_Ship_ListsTheRosterNameOfEachBunkOnItsComputer()
    {
        var ship = Hauled.Ship(Remained.Named);

        var roster = ship.Documents.Single(document => document.Kind == DocumentKind.CrewRoster);

        Assert.Equal(
            string.Join('\n', ship.Roster.Select((name, at) => $"Bunk {at + 1}: {name}")),
            roster.Text);
        Assert.StartsWith("CREW ROSTER\n", roster.Shown, StringComparison.Ordinal);
    }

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
    public static void Define_RemainsWithATape_NameACrewMemberOfTheShipsRosterByTheirBunk()
    {
        var seed = Remained.Named;
        var roster = Hauled.Ship(seed).Roster;

        var suit = Remained.In(seed).First(part => part.Signs.Count > 0);

        var sign = Assert.Single(suit.Signs);
        Assert.Equal(roster, suit.Roster);
        Assert.Contains(sign.Text, roster);
        Assert.Equal(SignFacing.Tag, sign.Facing);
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
    [Trait("Example", "E10")]
    public static void Graph_RemainsWithATape_AreMatchedToTheRoster()
    {
        var graph = Hauled.Graph(Remained.Named);

        var suit = graph.Parts.First(part => Remains.Is(part) && part.Signs.Count > 0);

        Assert.Equal(suit.Signs[0].Text, Remains.NameOf(suit));
    }

    [Fact]
    public static void Define_AnySeed_KeepsEveryOtherPartsConditionAsItRolled()
    {
        var parts = Hauled.Definition(Remained.Named).Parts.Where(part => part.Kind == PartKind.Component);

        Assert.All(parts, part => Assert.InRange(part.Condition ?? -1, 0.5, 1));
    }
}
