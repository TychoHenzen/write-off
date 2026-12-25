using WriteOff.Core.Tuning;

namespace WriteOff.Core.Generation;

/// <summary>The checks of <c>Data/generator.json</c>: every number the generator reads and every set of them.</summary>
internal static class GeneratorChecks
{
    public static IEnumerable<string> Problems(GeneratorTunables tunables) =>
        Numbers(tunables)
            .Concat(tunables.Keel.Problems())
            .Concat(tunables.Door.Problems())
            .Concat(tunables.Airlock.Problems())
            .Concat(Conditioning.Problems(tunables.PartCondition))
            .Concat(Sets(tunables))
            .Concat(tunables.Remains.Problems(tunables.Crew.Most))
            .Concat(tunables.Value.Problems())
            .Concat(GeneratorFit.Problems(tunables));

    private static IEnumerable<string> Numbers(GeneratorTunables tunables) =>
        TuningChecks.Positive("plate_thickness", tunables.PlateThickness)
            .Concat(TuningChecks.Positive("bolt_inset", tunables.BoltInset))
            .Concat(TuningChecks.Positive("sign_lift", tunables.SignLift))
            .Concat(TuningChecks.Positive("furniture_move", tunables.FurnitureMove))
            .Concat(TuningChecks.Positive("suit_width", tunables.SuitWidth))
            .Concat(TuningChecks.Positive("max_rejects", tunables.MaxRejects))
            .Concat(TuningChecks.Positive("batch_size", tunables.BatchSize))
            .Concat(TuningChecks.Positive("batch_scan", tunables.BatchScan));

    private static IEnumerable<string> Sets(GeneratorTunables tunables) =>
        tunables.Crew.Problems()
            .Concat(tunables.Makers.Problems())
            .Concat(tunables.Modules.Problems())
            .Concat(tunables.Roles.Problems())
            .Concat(tunables.Layout.Problems())
            .Concat(tunables.Lines.Problems())
            .Concat(tunables.Fittings.Problems())
            .Concat(tunables.Outfit.Problems())
            .Concat(tunables.History.Problems())
            .Concat(tunables.Registry.Problems());
}
