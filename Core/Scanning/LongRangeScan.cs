using WriteOff.Core.Ships;

namespace WriteOff.Core.Scanning;

/// <summary>What a long-range scan reads off a wreck, each value as an estimate.</summary>
public sealed record LongRangeScan(Estimate Mass)
{
    public static LongRangeScan Of(ShipDefinition ship)
    {
        var mass = ship.Mass();
        // ASSUMPTION: the scanner reads mass give or take a seventh, the share in the example's "1,400 t, give or take
        // 200 t". It belongs in Data/ once a scan takes tunables; Of takes none yet.
        var giveOrTake = mass / 7;
        return new LongRangeScan(new Estimate(mass - giveOrTake, mass + giveOrTake));
    }
}
