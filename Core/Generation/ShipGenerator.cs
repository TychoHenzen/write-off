namespace WriteOff.Core.Generation;

/// <summary>Turns a seed into one ship.</summary>
public static class ShipGenerator
{
    public static GeneratedShip Generate(int seed) => new(new ShipStats(ShipRole.Hauler));
}
