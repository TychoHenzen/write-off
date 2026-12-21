using WriteOff.Core.Generation;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>Each maker puts its breakers and valves, and writes on its ships, its own way.</summary>
public sealed class ShipGeneratorFittingTests
{
    [Fact]
    [Trait("Example", "E3")]
    public static void Generate_MeridianSeedsOneTo200_LabelsABreakerAndAValveAtEveryModuleJoint() =>
        Assert.All(Built(ShipMaker.MeridianKinetic), ship =>
        {
            var walls = Enumerable.Range(1, ship.Modules.Count - 1).Select(rear => (Fore: rear - 1, Aft: rear));
            var clamps = ship.Pods.Select((pod, at) => (Fore: pod.Host, Aft: ship.Modules.Count + at));
            var expected = walls.Concat(clamps).SelectMany(joint => new[]
            {
                (FittingKind.Breaker, joint.Fore, joint.Aft, "BREAKER"),
                (FittingKind.Valve, joint.Fore, joint.Aft, "VALVE"),
            });

            var fitted = ship.Fittings.Select(fitting => (fitting.Kind, fitting.Fore, fitting.Aft, fitting.Label));

            Assert.Equal(expected, fitted);
        });

    [Fact]
    [Trait("Example", "E3")]
    public static void Generate_HalvorsenSeedsOneTo200_PutsItsBreakerAndValveInsideTheReactorModule() =>
        Assert.All(Built(ShipMaker.HalvorsenYards), ship =>
        {
            Assert.Equal([FittingKind.Breaker, FittingKind.Valve], ship.Fittings.Select(fitting => fitting.Kind));
            Assert.All(ship.Fittings, fitting =>
            {
                Assert.False(fitting.AtJoint);
                Assert.Equal(ModuleKind.Reactor, ship.Modules[fitting.Aft].Kind);
                Assert.Empty(fitting.Label);
            });
        });

    [Fact]
    [Trait("Example", "E3")]
    public static void Generate_HalvorsenSeedsOneTo200_StencilsFuelOnlyOnTheFuelMainThroughTheCargo() =>
        Assert.All(Built(ShipMaker.HalvorsenYards), ship =>
        {
            var stencilled = ship.Lines
                .SelectMany(line => line.Runs.Select(run => (line.Network, ship.Modules[run.Module].Kind, run.Stencil)))
                .Where(run => run.Stencil.Length > 0);

            Assert.Equal([(NetworkKind.Fuel, ModuleKind.Cargo, "FUEL")], stencilled.Distinct());
        });

    private static IEnumerable<GeneratedShip> Built(ShipMaker maker) =>
        Enumerable.Range(1, 200).Select(Hauled.Ship).Where(ship => ship.Stats.Maker == maker);
}
