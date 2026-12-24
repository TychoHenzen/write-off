using WriteOff.Core.Survival;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Station;

/// <summary>The self-sufficiency modules the Tender sells, read from <c>Data/modules.json</c>.</summary>
public sealed record ModuleTunables : ITunables
{
    /// <summary>The modules in the order the catalogue lists them.</summary>
    public required IReadOnlyList<StationModule> Modules { get; init; }

    /// <summary>The shredder, which the catalogue lists after the modules.</summary>
    public required ShredderTunables Shredder { get; init; }

    /// <summary><paramref name="daily"/> at a station that runs the modules <paramref name="owned"/> names.</summary>
    public SurvivalTunables Effective(SurvivalTunables daily, IEnumerable<string> owned) =>
        Modules.Where(module => owned.Contains(module.Id)).Aggregate(daily, (use, module) => module.Runs(use));

    public IEnumerable<string> Problems() =>
        TuningChecks.Repeated("modules", Modules.Select(module => module.Id))
            .Concat(Modules.Count > 0 ? [] : ["modules must list at least one module"])
            .Concat(Modules.SelectMany(Problems))
            .Concat(Shredder.Problems());

    private static IEnumerable<string> Problems(StationModule module) =>
        TuningChecks.Positive($"modules.{module.Id}.price", module.Price)
            .Concat(TuningChecks.Positive($"modules.{module.Id}.saves", module.Saves))
            .Concat(module.Saves <= 1 ? [] : [$"modules.{module.Id}.saves must be 1 or less, was {module.Saves}"])
            .Concat(module.RunningKits >= 0 ? [] : [$"modules.{module.Id}.running_kits must not be below 0"])
            .Concat((module.Supply is SupplyKind.Food or SupplyKind.Water or SupplyKind.Oxygen)
                ? []
                : [$"modules.{module.Id}.supply must be food, water or oxygen, was {module.Supply}"]);
}
