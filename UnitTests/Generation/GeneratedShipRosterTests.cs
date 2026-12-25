using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>Each ship has a crew roster of names, which the tapes on the suits aboard match.</summary>
public sealed class GeneratedShipRosterTests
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
    public static void Graph_RemainsWithATape_AreMatchedToTheRoster()
    {
        var graph = Hauled.Graph(Remained.Named);

        var suit = graph.Parts.First(part => Remains.Is(part) && part.Signs.Count > 0);

        Assert.Equal(suit.Signs[0].Text, Remains.NameOf(suit));
    }
}
