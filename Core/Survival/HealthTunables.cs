using WriteOff.Core.Tuning;

namespace WriteOff.Core.Survival;

/// <summary>Health limits and injury costs, read from <c>Data/health.json</c>.</summary>
public sealed record HealthTunables : ITunables
{
    public required double Maximum { get; init; }
    public required double BlowoutDamage { get; init; }
    public required double FireDamage { get; init; }
    public required double TreatmentHealing { get; init; }
    public required double RescueHealth { get; init; }
    public required double PieceMinimumKg { get; init; }
    public required double JoulesPerHealth { get; init; }
    public required double MaximumPieceDamage { get; init; }

    public IEnumerable<string> Problems() =>
        TuningChecks.Positive("maximum", Maximum)
            .Concat(TuningChecks.Positive("blowout_damage", BlowoutDamage))
            .Concat(TuningChecks.Positive("fire_damage", FireDamage))
            .Concat(TuningChecks.Positive("treatment_healing", TreatmentHealing))
            .Concat(TuningChecks.Positive("rescue_health", RescueHealth))
            .Concat(TuningChecks.Positive("piece_minimum_kg", PieceMinimumKg))
            .Concat(TuningChecks.Positive("joules_per_health", JoulesPerHealth))
            .Concat(TuningChecks.Positive("maximum_piece_damage", MaximumPieceDamage));
}
