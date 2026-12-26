namespace WriteOff.Core.Survival;

/// <summary>Applies injury and medical treatment to the player's health and stores.</summary>
public sealed class HealthCare(HealthTunables tunables)
{
    /// <summary>Health after <paramref name="damage"/> points of injury.</summary>
    public static Supplies Injured(Supplies stored, double damage) =>
        stored with { Health = Math.Max(0, stored.Health - damage) };

    /// <summary>Health after one piece collision, or no change for a piece below the minimum mass.</summary>
    public Supplies HitByPiece(Supplies stored, double massKg, double closingSpeed)
    {
        if (massKg < tunables.PieceMinimumKg)
        {
            return stored;
        }

        var speed = Math.Round(closingSpeed, 2);
        var joules = massKg * speed * speed / 2;
        var damage = Math.Min(tunables.MaximumPieceDamage, Math.Floor(joules / tunables.JoulesPerHealth));
        return Injured(stored, damage);
    }

    /// <summary>Uses treatment to restore health when available and needed.</summary>
    public Supplies Treated(Supplies stored) =>
        stored.MedicalTreatments < 1 || stored.Health >= tunables.Maximum
            ? stored
            : stored with
            {
                Health = Math.Min(tunables.Maximum, stored.Health + tunables.TreatmentHealing),
                MedicalTreatments = stored.MedicalTreatments - 1,
            };
}
