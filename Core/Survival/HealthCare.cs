namespace WriteOff.Core.Survival;

/// <summary>Applies injury and medical treatment to the player's health and stores.</summary>
public sealed class HealthCare(HealthTunables tunables)
{
    /// <summary>Health after <paramref name="damage"/> points of injury.</summary>
    public static Supplies Injured(Supplies stored, double damage) =>
        stored with { Health = Math.Max(0, stored.Health - damage) };

    /// <summary>Health after one piece collision, or no change for a piece below the minimum mass.</summary>
    public Supplies HitByPiece(Supplies stored, double massKg, double closingSpeed) =>
        massKg < tunables.PieceMinimumKg
            ? stored
            : Injured(stored, Math.Min(tunables.MaximumPieceDamage,
                Math.Floor(massKg * closingSpeed * closingSpeed / 2 / tunables.JoulesPerHealth)));

    /// <summary>Uses one treatment and restores health, or leaves the stores unchanged when unavailable or unneeded.</summary>
    public Supplies Treated(Supplies stored) =>
        stored.MedicalTreatments < 1 || stored.Health >= tunables.Maximum
            ? stored
            : stored with
            {
                Health = Math.Min(tunables.Maximum, stored.Health + tunables.TreatmentHealing),
                MedicalTreatments = stored.MedicalTreatments - 1,
            };
}
