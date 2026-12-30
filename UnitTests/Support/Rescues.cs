using WriteOff.Core.Survival;

namespace WriteOff.UnitTests.Support;

/// <summary>The days the distress call tests start from.</summary>
internal static class Rescues
{
    public static readonly SurvivalTunables Tunables = DataFile.Load<SurvivalTunables>("survival.json");

    public static readonly HealthTunables Health = DataFile.Load<HealthTunables>("health.json");

    public static readonly DistressCall Call = new(Tunables, DataFile.Load<DistressTunables>("distress.json"), Health);

    /// <summary>A day on which the station's air has run out, with this many days of food and water in store.</summary>
    public static StationDay OutOfAir(double days) =>
        new Upkeep(Tunables).FirstDay() with
        {
            Stored = new Supplies
            {
                FoodKcal = days * Tunables.DailyFoodKcal,
                WaterLitres = days * Tunables.DailyWaterLitres,
                OxygenKg = 0,
            },
        };
}
