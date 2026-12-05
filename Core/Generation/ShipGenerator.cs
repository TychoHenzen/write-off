using WriteOff.Core.Materials;

namespace WriteOff.Core.Generation;

/// <summary>Turns a seed into one ship.</summary>
public static class ShipGenerator
{
    public static GeneratedShip Generate(int seed) => new(HaulerStats(seed), HaulerLayout());

    // ASSUMPTION: an odd seed gives a Halvorsen hauler and an even seed a Meridian one, because nothing yet says
    // how a seed picks its maker.
    private static ShipStats HaulerStats(int seed) =>
        int.IsOddInteger(seed)
            ? HaulerBy(ShipMaker.HalvorsenYards, ShipEra.Early, new Material("ferrous"))
            : HaulerBy(ShipMaker.MeridianKinetic, ShipEra.Middle, new Material("light_alloy"));

    // ASSUMPTION: every hauler is 55 m long, because nothing yet says how a seed picks a length from 30 to 80 m.
    private static ShipStats HaulerBy(ShipMaker maker, ShipEra era, Material hull) =>
        new()
        {
            Role = ShipRole.Hauler,
            Length = 55f,
            Maker = maker,
            Era = era,
            FrameMaterial = hull,
            PlateMaterial = hull,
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
}
