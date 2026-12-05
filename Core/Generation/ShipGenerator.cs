using WriteOff.Core.Materials;

namespace WriteOff.Core.Generation;

/// <summary>Turns a seed into one ship.</summary>
public static class ShipGenerator
{
    private static readonly MakerStyle Halvorsen =
        new(ShipMaker.HalvorsenYards, ShipEra.Early, new Material("ferrous"));

    private static readonly MakerStyle Meridian =
        new(ShipMaker.MeridianKinetic, ShipEra.Middle, new Material("light_alloy"));

    public static GeneratedShip Generate(int seed)
    {
        var modules = HaulerLayout();
        return new()
        {
            Stats = HaulerStats(seed),
            Modules = modules,
            Lines = [FuelMain(modules), PowerMain(modules)],
            Fittings = HaulerFittings(),
        };
    }

    // ASSUMPTION: an odd seed gives a Halvorsen hauler and an even seed a Meridian one, because nothing yet says
    // how a seed picks its maker.
    private static ShipStats HaulerStats(int seed) => HaulerBy(int.IsOddInteger(seed) ? Halvorsen : Meridian);

    // ASSUMPTION: every hauler is 55 m long, because nothing yet says how a seed picks a length from 30 to 80 m.
    private static ShipStats HaulerBy(MakerStyle style) =>
        new()
        {
            Role = ShipRole.Hauler,
            Length = 55f,
            Maker = style.Maker,
            Era = style.Era,
            FrameMaterial = style.Hull,
            PlateMaterial = style.Hull,
        };

    // ASSUMPTION: every hauler has one cargo module, because nothing yet says how a seed picks how many.
    private static ShipModule[] HaulerLayout() =>
        [
            new(ModuleKind.Bridge),
            new(ModuleKind.Quarters),
            new(ModuleKind.Cargo),
            new(ModuleKind.Reactor),
            new(ModuleKind.Drive),
        ];

    // ASSUMPTION: every hauler's fuel main runs under the cargo deck and through no other module yet, because
    // only Halvorsen's route is stated and nothing yet says what the main connects.
    private static ShipLine FuelMain(ShipModule[] modules)
    {
        var cargo = Array.FindIndex(modules, module => module.Kind == ModuleKind.Cargo);
        return new(NetworkKind.Fuel, [new(cargo, RunPlace.UnderDeck)]);
    }

    // ASSUMPTION: one power cable runs under the deck of every module, because nothing yet says how power is
    // routed and under the deck is the only place a run can be.
    private static ShipLine PowerMain(ShipModule[] modules)
    {
        var runs = modules.Select((_, at) => new LineRun(at, RunPlace.UnderDeck));
        return new(NetworkKind.Power, [.. runs]);
    }

    // ASSUMPTION: every hauler has one breaker and one valve where the first two modules join, because only
    // Meridian's joints are stated and nothing yet says how many fittings a ship has or which lines they shut.
    private static ShipFitting[] HaulerFittings() =>
        [new(FittingKind.Breaker, 0, 1), new(FittingKind.Valve, 0, 1)];

    /// <summary>What a maker always builds the same way: its era and the metal of its frames and plates.</summary>
    private sealed record MakerStyle(ShipMaker Maker, ShipEra Era, Material Hull);
}
