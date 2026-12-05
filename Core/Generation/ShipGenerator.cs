namespace WriteOff.Core.Generation;

/// <summary>Turns a seed into one ship.</summary>
public static class ShipGenerator
{
    // ASSUMPTION: every hauler is 55 m long, because nothing yet says how a seed picks a length from 30 to 80 m.
    public static GeneratedShip Generate(int seed) => new(new ShipStats(ShipRole.Hauler, 55f));
}
