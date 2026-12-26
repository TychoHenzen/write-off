using WriteOff.Core.Survival;

namespace WriteOff.Game.Bay;

public sealed class StationHealth(StationStores stores, HealthTunables tunables)
{
    private readonly HealthCare _health = new(tunables);

    public void Injure(double damage) =>
        stores.Track(stores.Today with { Stored = HealthCare.Injured(stores.Today.Stored, damage) });

    public void Treat() =>
        stores.Track(stores.Today with { Stored = _health.Treated(stores.Today.Stored) });

    public void HitByPiece(double massKg, double closingSpeed) =>
        stores.Track(stores.Today with { Stored = _health.HitByPiece(stores.Today.Stored, massKg, closingSpeed) });

    public void HurtByBlowout() => Injure(tunables.BlowoutDamage);

    public void HurtByFire() => Injure(tunables.FireDamage);
}
