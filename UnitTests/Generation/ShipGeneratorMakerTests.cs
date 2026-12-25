using WriteOff.Core.Generation;
using WriteOff.Core.Materials;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

public sealed class ShipGeneratorMakerTests
{
    [Fact]
    [Trait("Example", "E3")]
    public static void Generate_SeedsOneTo200_EachMakerBuildsInItsOwnMetal()
    {
        var (steel, aluminium) = (new Material("ferrous"), new Material("light_alloy"));
        var polymer = new Material("polymer");

        var looks = Enumerable.Range(1, 200)
            .Select(seed => Hauled.Ship(seed).Stats)
            .Select(stats => (stats.Maker, stats.FrameMaterial, stats.PlateMaterial))
            .Distinct()
            .OrderBy(look => look.Maker)
            .ToArray();

        Assert.Equal(
            [
                (ShipMaker.HalvorsenYards, steel, steel),
                (ShipMaker.MeridianKinetic, aluminium, aluminium),
                (ShipMaker.CorvaneHaulage, steel, steel),
                (ShipMaker.SatoBrandt, polymer, polymer),
            ],
            looks);
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void Generate_HalvorsenSeedsOneTo200_FuelMainRunsUnderTheCargoDeck()
    {
        var halvorsens = Hauled.Haulers(200)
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
        var meridians = Hauled.Haulers(200)
            .Where(ship => ship.Stats.Maker == ShipMaker.MeridianKinetic);

        Assert.All(meridians, ship =>
        {
            var fittings = ship.Fittings
                .Where(fitting => fitting.Kind is FittingKind.Breaker or FittingKind.Valve)
                .ToArray();

            Assert.Contains(fittings, fitting => fitting.Kind == FittingKind.Breaker);
            Assert.Contains(fittings, fitting => fitting.Kind == FittingKind.Valve);
            // Two modules join at a wall of the spine, or where a pod is clamped to its host.
            Assert.All(fittings, fitting => Assert.Equal(
                fitting.Aft < ship.Modules.Count ? fitting.Aft - 1 : ship.Pods[fitting.Aft - ship.Modules.Count].Host,
                fitting.Fore));
        });
    }
}
