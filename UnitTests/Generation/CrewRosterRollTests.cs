using WriteOff.UnitTests.Support;
using Xunit;
namespace WriteOff.UnitTests.Generation;

/// <summary>The roll that starts a crew roster is not the roll that counts the escape pods that left.</summary>
public sealed class CrewRosterRollTests
{
    private const int Seeds = 200;

    [Fact]
    [Trait("Example", "E10")]
    public static void Roster_SeedsWithTheSameNumberOfPodsLeft_StartOnManyDifferentNames()
    {
        var ships = Enumerable.Range(1, Seeds).Select(Hauled.Ship).ToList();

        var starts = ships.GroupBy(ship => ship.Escape.Launched)
            .ToDictionary(group => group.Key, group => group.Select(ship => ship.Roster[0]).Distinct().Count());

        // One shared roll pins the start to a few names for each pod count: 4 of 12 with 2 cradles.
        Assert.All(starts, pair => Assert.True(pair.Value > 4, $"{pair.Value} start names with {pair.Key} pods left"));
    }
}
