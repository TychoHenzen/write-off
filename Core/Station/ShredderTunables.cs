using WriteOff.Core.Materials;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.Core.Survival;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Station;

/// <summary>
/// The shredder the Tender sells: a machine with a hopper of its own, which sorts what the hopper holds into graded
/// metal bins on each night it is switched on, and takes power to run.
/// </summary>
public sealed record ShredderTunables
{
    /// <summary>The name the save keeps the shredder by, in the station's list of built modules.</summary>
    public const string Id = "shredder";

    /// <summary>What the catalogue calls the shredder.</summary>
    public required string Name { get; init; }

    /// <summary>What the Tender charges for the shredder once, in credits.</summary>
    public required double Price { get; init; }

    /// <summary>The power the shredder uses on each night it runs, in kWh.</summary>
    public required double PowerKwh { get; init; }

    /// <summary>The streams it recovers, one bin each.</summary>
    public required IReadOnlyList<ShredTarget> Targets { get; init; }

    /// <summary><paramref name="use"/> plus the shredder's power, if it runs on <paramref name="today"/>.</summary>
    public SurvivalTunables Runs(SurvivalTunables use, StationDay today) =>
        today.ShredderRuns ? use with { DailyPowerKwh = use.DailyPowerKwh + this.PowerKwh } : use;

    /// <summary>What the shredder sends to each target's bin from <paramref name="hopper"/>, bar empty ones.</summary>
    public IReadOnlyList<ShreddedBin> Shred(IReadOnlyList<Piece> hopper) =>
        [.. this.Targets.Select(target => target.Recover(hopper)).Where(bin => bin.Lot.Total > 0)];

    internal IEnumerable<string> Problems() =>
        TuningChecks.Positive("shredder.price", this.Price)
            .Concat(TuningChecks.Positive("shredder.power_kwh", this.PowerKwh))
            .Concat(this.Targets.Count > 0 ? [] : ["shredder.targets must list at least one target"])
            .Concat(TuningChecks.Repeated("shredder.targets", this.Targets.Select(target => target.MaterialId)))
            .Concat(this.Targets.SelectMany(Problems));

    private static IEnumerable<string> Problems(ShredTarget target)
    {
        var name = $"shredder.targets.{target.MaterialId}";
        return Material.Ids.Blank($"{name}.material", [target.MaterialId])
            .Concat(TuningChecks.Positive($"{name}.recovery", target.Recovery))
            .Concat(target.Recovery <= 1 ? [] : [$"{name}.recovery must be 1 or less"])
            .Concat(target.Fines is > 0 and < 1 ? [] : [$"{name}.fines must be above 0 and below 1"]);
    }
}
