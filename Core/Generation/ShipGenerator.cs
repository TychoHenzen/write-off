namespace WriteOff.Core.Generation;

/// <summary>Turns a seed into one ship.</summary>
public static class ShipGenerator
{
    public static GeneratedShip Generate(int seed) => new(HaulerStats(), HaulerLayout());

    // ASSUMPTION: every hauler is a 55 m early ship from Halvorsen Yards, because nothing yet says how a seed
    // picks a length from 30 to 80 m or one of the two makers.
    private static ShipStats HaulerStats() =>
        new()
        {
            Role = ShipRole.Hauler,
            Length = 55f,
            Maker = ShipMaker.HalvorsenYards,
            Era = ShipEra.Early,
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
