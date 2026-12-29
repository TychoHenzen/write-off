using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>Corvane ships are refitted again and again, so each carries a module another maker built.</summary>
public sealed class CorvaneRefitTests
{
    private static IEnumerable<GeneratedShip> Ships => Refits.Ships;

    private static IEnumerable<GeneratedShip> Corvane => Refits.Corvane;

    [Fact]
    [Trait("Example", "E1")]
    public static void Draft_EveryCorvaneShip_CarriesAModuleAnotherMakerBuilt()
    {
        Assert.True(Corvane.Count() >= 20);
        Assert.All(Corvane, ship => Assert.Contains(
            ship.Modules,
            module => module.Maker is { } maker && maker != ShipMaker.CorvaneHaulage));
    }

    [Fact]
    [Trait("Example", "E1")]
    public static void Draft_EveryCorvaneShip_CarriesExactlyOneSuchModule() =>
        Assert.All(Corvane, ship => Assert.Single(ship.Modules, module => module.Maker is not null));

    [Fact]
    [Trait("Example", "E1")]
    public static void Draft_ShipsOfOtherMakers_CarryNoModuleOfAnotherMaker() =>
        Assert.All(
            Ships.Where(ship => ship.Stats.Maker != ShipMaker.CorvaneHaulage),
            ship => Assert.All(ship.Modules, module => Assert.Null(module.Maker)));

    [Fact]
    [Trait("Example", "E1")]
    public static void Draft_CorvaneShips_TakeTheirModuleFromBothMakersAndFromManyPlaces()
    {
        var refits = Corvane.Select(ship => ship.Modules.Single(module => module.Maker is not null)).ToList();

        Assert.Equal(
            [ShipMaker.HalvorsenYards, ShipMaker.MeridianKinetic],
            refits.Select(module => module.Maker!.Value).Distinct().Order());
        Assert.True(refits.Select(module => module.Kind).Distinct().Count() >= 3);
    }

    [Fact]
    [Trait("Example", "E1")]
    public static void Draft_ARefittedMeridianModule_HasALabelledBreakerAndValveWhereItJoinsTheOneBeforeIt() =>
        Assert.All(Corvane, ship =>
        {
            var at = ship.Modules.ToList().FindIndex(module => module.Maker == ShipMaker.MeridianKinetic);
            if (at < 1)
            {
                return;
            }

            var labelled = ship.Fittings.Where(fitting => fitting.Fore == at - 1 && fitting.Aft == at);
            Assert.Equal(["BREAKER", "VALVE"], labelled.Select(fitting => fitting.Label));
        });

    [Fact]
    [Trait("Example", "E1")]
    public static void Define_EveryRefittedModule_StencilsItsMakerOverTheEntrance() =>
        Assert.All(Corvane, ship =>
        {
            var donor = ship.Modules.Single(module => module.Maker is not null).Maker!.Value;
            var room = HullPlan.Of(ship, Hauled.Tunables).Rooms
                .Single(candidate => candidate.Module.Maker == donor);
            var entranceRing = room.Index == 0 ? room.Shape.Bays : 0;
            var entranceFacing = room.Index == 0 ? SignFacing.Fore : SignFacing.Aft;
            var entrance = Hauled.Definition(ship.Seed).Parts.Single(part =>
                part.Id == $"{room.Id}-ring{entranceRing}-roof");

            var stencil = donor switch
            {
                ShipMaker.HalvorsenYards => "HALVORSEN",
                ShipMaker.MeridianKinetic => "MERIDIAN",
                _ => throw new InvalidOperationException($"Unexpected Corvane donor {donor}."),
            };
            Assert.Contains(entrance.Signs, sign => sign.Text == stencil && sign.Facing == entranceFacing);
        });

    [Fact]
    [Trait("Example", "E1")]
    public static void Draft_ARefittedHalvorsenHold_StencilsItsFuelMainLikeHalvorsenDoes()
    {
        var refitted = Refits.Refitted(ShipMaker.HalvorsenYards, ModuleKind.Cargo);
        var holds = Corvane.Where(ship => ship.Modules.Any(refitted)).ToList();

        Assert.NotEmpty(holds);
        Assert.All(holds, ship => Assert.Equal(
            ["FUEL"],
            Stencilled(ship).Where(run => ship.Modules[run.Module].Maker is not null).Select(run => run.Stencil)
                .Distinct()));
    }

    private static IEnumerable<LineRun> Stencilled(GeneratedShip ship) =>
        ship.Lines.SelectMany(line => line.Runs).Where(run => run.Stencil.Length > 0);
}
