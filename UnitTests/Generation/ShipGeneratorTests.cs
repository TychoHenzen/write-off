using WriteOff.Core.Generation;
using WriteOff.Core.Materials;
using Xunit;

namespace WriteOff.UnitTests.Generation;

public sealed class ShipGeneratorTests
{
    [Fact]
    [Trait("Example", "E1")]
    public static void Generate_SeedOne_IsAHauler() =>
        Assert.Equal(ShipRole.Hauler, ShipGenerator.Generate(1).Stats.Role);

    [Fact]
    [Trait("Example", "E1")]
    public static void Generate_SeedOne_IsThirtyToEightyMetresLong() =>
        Assert.InRange(ShipGenerator.Generate(1).Stats.Length, 30f, 80f);

    [Fact]
    [Trait("Example", "E1")]
    public static void Generate_SeedOne_NamesHalvorsenEarlyOrMeridianMiddle()
    {
        var stats = ShipGenerator.Generate(1).Stats;

        Assert.Contains(
            (stats.Maker, stats.Era),
            new[] { (ShipMaker.HalvorsenYards, ShipEra.Early), (ShipMaker.MeridianKinetic, ShipEra.Middle) });
    }

    [Fact]
    [Trait("Example", "E2")]
    public static void Generate_SeedsOneTo200_BridgeAndQuartersForwardCargoMidshipsReactorAndDriveAft() =>
        Assert.All(Enumerable.Range(1, 200), seed =>
        {
            var kinds = ShipGenerator.Generate(seed).Modules.Select(module => module.Kind).ToArray();

            Assert.Equal([ModuleKind.Bridge, ModuleKind.Quarters], kinds[..2]);
            Assert.Contains(ModuleKind.Cargo, kinds[2..^2]);
            Assert.Equal([ModuleKind.Reactor, ModuleKind.Drive], kinds[^2..]);
        });

    [Fact]
    [Trait("Example", "E2")]
    public static void Generate_SeedsOneTo200_BridgeAndQuartersHaveAnAirlock() =>
        Assert.All(Enumerable.Range(1, 200), seed =>
        {
            var modules = ShipGenerator.Generate(seed).Modules;

            Assert.True(modules[0].HasAirlock, $"seed {seed}: the bridge has no airlock");
            Assert.True(modules[1].HasAirlock, $"seed {seed}: the quarters have no airlock");
        });

    [Fact]
    [Trait("Example", "E3")]
    public static void Generate_SeedsOneTo200_HalvorsenBuildsInSteelAndMeridianInAluminium()
    {
        var (steel, aluminium) = (new Material("ferrous"), new Material("light_alloy"));

        var looks = Enumerable.Range(1, 200)
            .Select(seed => ShipGenerator.Generate(seed).Stats)
            .Select(stats => (stats.Maker, stats.FrameMaterial, stats.PlateMaterial))
            .Distinct()
            .OrderBy(look => look.Maker)
            .ToArray();

        Assert.Equal(
            [(ShipMaker.HalvorsenYards, steel, steel), (ShipMaker.MeridianKinetic, aluminium, aluminium)],
            looks);
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void Generate_HalvorsenSeedsOneTo200_FuelMainRunsUnderTheCargoDeck()
    {
        var halvorsens = Enumerable.Range(1, 200)
            .Select(ShipGenerator.Generate)
            .Where(ship => ship.Stats.Maker == ShipMaker.HalvorsenYards);

        Assert.All(halvorsens, ship =>
        {
            var cargoRuns = ship.Lines
                .Where(line => line.Network == NetworkKind.Fuel)
                .SelectMany(line => line.Runs)
                .Where(run => ship.Modules[run.Module].Kind == ModuleKind.Cargo)
                .ToArray();

            Assert.NotEmpty(cargoRuns);
            Assert.All(cargoRuns, run => Assert.Equal(RunPlace.UnderDeck, run.Place));
        });
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void Generate_MeridianSeedsOneTo200_EveryBreakerAndValveSitsWhereTwoModulesJoin()
    {
        var meridians = Enumerable.Range(1, 200)
            .Select(ShipGenerator.Generate)
            .Where(ship => ship.Stats.Maker == ShipMaker.MeridianKinetic);

        Assert.All(meridians, ship =>
        {
            var fittings = ship.Fittings
                .Where(fitting => fitting.Kind is FittingKind.Breaker or FittingKind.Valve)
                .ToArray();

            Assert.Contains(fittings, fitting => fitting.Kind == FittingKind.Breaker);
            Assert.Contains(fittings, fitting => fitting.Kind == FittingKind.Valve);
            Assert.All(fittings, fitting => Assert.Equal(fitting.Fore + 1, fitting.Aft));
        });
    }

    [Fact]
    [Trait("Example", "E4")]
    public static void Generate_SeedsOneTo200_EveryModuleDrawingPowerHasOneCableToTheModuleFeedingIt() =>
        Assert.All(Enumerable.Range(1, 200).Select(ShipGenerator.Generate), ship =>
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
    public static void Generate_SeedsOneTo200_EveryModuleDrawingDataFuelOrCoolantHasOneLineToTheModuleFeedingIt()
    {
        var networks = new[] { NetworkKind.Data, NetworkKind.Fuel, NetworkKind.Coolant };

        Assert.All(Enumerable.Range(1, 200).Select(ShipGenerator.Generate), ship =>
            Assert.All(networks, network =>
            {
                var positions = Enumerable.Range(0, ship.Modules.Count).ToArray();
                var feeder = Assert.Single(positions.Where(at => ship.Modules[at].Feeds.Contains(network)).ToArray());
                var drawers = positions.Where(at => ship.Modules[at].Draws.Contains(network)).ToArray();

                Assert.NotEmpty(drawers);
                Assert.All(drawers, drawer => Assert.Contains(
                    ship.Lines,
                    line => line.Network == network && RunsThroughEveryModuleBetween(line, drawer, feeder)));
            }));
    }

    private static bool RunsThroughEveryModuleBetween(ShipLine line, int from, int to)
    {
        var reached = line.Runs.Select(run => run.Module).ToHashSet();
        return Enumerable.Range(Math.Min(from, to), Math.Abs(to - from) + 1).All(reached.Contains);
    }
}
