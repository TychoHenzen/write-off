using WriteOff.Core.Generation;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

public sealed class ShipGeneratorLineTests
{
    [Fact]
    [Trait("Example", "E4")]
    public static void Generate_SeedsOneTo200_EveryModuleDrawingPowerHasOneCableToTheModuleFeedingIt() =>
        Assert.All(Enumerable.Range(1, 200).Select(Hauled.Ship), ship =>
        {
            var positions = Enumerable.Range(0, ship.Modules.Count).ToArray();
            var feeder = Assert.Single(
                positions.Where(at => ship.Modules[at].Feeds.Contains(NetworkKind.Power)).ToArray());
            var drawers = positions.Where(at => ship.Modules[at].Draws.Contains(NetworkKind.Power)).ToArray();

            Assert.NotEmpty(drawers);
            Assert.All(drawers, drawer => Assert.Contains(
                ship.Lines,
                line => line.Network == NetworkKind.Power && RunsThroughEveryModuleBetween(line, drawer, feeder)));
        });

    [Fact]
    [Trait("Example", "E4")]
    public static void Generate_SeedsOneTo200_EveryModuleDrawingDataFuelOrCoolantHasOneLineToEveryModuleFeedingIt()
    {
        var networks = new[] { NetworkKind.Data, NetworkKind.Fuel, NetworkKind.Coolant };

        Assert.All(Enumerable.Range(1, 200).Select(Hauled.Ship), ship =>
            Assert.All(networks, network =>
            {
                var positions = Enumerable.Range(0, ship.Modules.Count).ToArray();
                // A longer hauler has more than one cargo hold, and each feeds fuel.
                var feeders = positions.Where(at => ship.Modules[at].Feeds.Contains(network)).ToArray();
                var drawers = positions.Where(at => ship.Modules[at].Draws.Contains(network)).ToArray();

                Assert.NotEmpty(feeders);
                Assert.NotEmpty(drawers);
                Assert.All(drawers, drawer => Assert.All(feeders, feeder => Assert.Contains(
                    ship.Lines,
                    line => line.Network == network && RunsThroughEveryModuleBetween(line, drawer, feeder))));
            }));
    }

    private static bool RunsThroughEveryModuleBetween(ShipLine line, int from, int to)
    {
        var reached = line.Runs.Select(run => run.Module).ToHashSet();
        return Enumerable.Range(Math.Min(from, to), Math.Abs(to - from) + 1).All(reached.Contains);
    }
}
