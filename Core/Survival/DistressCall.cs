namespace WriteOff.Core.Survival;

/// <summary>The rescue that ends a day on which the station's air and then the suit air have run out.</summary>
public sealed class DistressCall
{
    private readonly DistressTunables _tunables;

    // ASSUMPTION: the constructor takes the survival tunables before the rescue reads them, for the floor of 2 days'
    // use that a later case adds. A primary-constructor parameter that nothing reads fails the build.
    public DistressCall(SurvivalTunables survival, DistressTunables tunables)
    {
        _tunables = tunables;
    }

    /// <summary>The next morning after <paramref name="today"/>: the Tender took the player in, and the stores are cut.</summary>
    public StationDay Rescue(StationDay today) =>
        today with
        {
            Number = today.Number + 1,
            Stored = today.Stored with
            {
                FoodKcal = Remaining(today.Stored.FoodKcal),
                WaterLitres = Remaining(today.Stored.WaterLitres),
            },
        };

    private double Remaining(double stored) => stored * (1 - _tunables.SupplyLossFraction);
}
