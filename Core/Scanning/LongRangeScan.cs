using WriteOff.Core.Ships;

namespace WriteOff.Core.Scanning;

/// <summary>What a long-range scan reads off a wreck, each value as an estimate.</summary>
public sealed record LongRangeScan(Estimate Mass)
{
    public static LongRangeScan Of(ShipDefinition ship)
    {
        var mass = ship.Parts.Sum(part => part.Mass());
        return new LongRangeScan(new Estimate(mass, mass));
    }
}
