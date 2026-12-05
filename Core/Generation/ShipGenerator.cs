namespace WriteOff.Core.Generation;

/// <summary>Turns a seed into one ship.</summary>
public static class ShipGenerator
{
    // ASSUMPTION: every hauler is a 55 m early ship from Halvorsen Yards with one cargo module, because nothing
    // yet says how a seed picks a length from 30 to 80 m, one of the two makers or a number of cargo modules.
    public static GeneratedShip Generate(int seed) =>
        new(
            new ShipStats
            {
                Role = ShipRole.Hauler,
                Length = 55f,
                Maker = ShipMaker.HalvorsenYards,
                Era = ShipEra.Early,
            },
            [
                new(ModuleKind.Bridge),
                new(ModuleKind.Quarters),
                new(ModuleKind.Cargo),
                new(ModuleKind.Reactor),
                new(ModuleKind.Drive),
            ]);
}
