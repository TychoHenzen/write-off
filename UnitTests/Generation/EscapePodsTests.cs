using WriteOff.Core.Generation;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

public sealed class EscapePodsTests
{
    private static readonly IEnumerable<GeneratedShip> Ships = Enumerable.Range(1, 200).Select(Hauled.Ship).ToList();

    [Fact]
    public static void Draft_AnySeed_CarriesTheShippedNumberOfPodsAndLaunchesNoMoreThanThat() =>
        Assert.All(Ships, ship =>
        {
            Assert.Equal(Hauled.Tunables.History.EscapeCradles, ship.Escape.Cradles);
            Assert.InRange(ship.Escape.Launched, 0, ship.Escape.Cradles);
        });

    [Fact]
    public static void Draft_SeedsOneToTwoHundred_SomeLaunchedAPodAndSomeDidNot()
    {
        Assert.Contains(Ships, ship => ship.Escape.AnyLaunched);
        Assert.Contains(Ships, ship => !ship.Escape.AnyLaunched);
    }

    [Fact]
    public static void Draft_TheSeedTwice_LaunchesTheSamePods() =>
        Assert.Equal(Hauled.Ship(9).Escape, Hauled.Ship(9).Escape);

    [Fact]
    public static void Load_NoPods_FailsNamingTheCradles() =>
        Assert.Contains("escape_cradles", DataFile.ProblemOf<GeneratorTunables>(
            "generator.json",
            new DataFile.Edit("\"escape_cradles\": 2", "\"escape_cradles\": 0")), StringComparison.Ordinal);
}
