using WriteOff.Core.Readouts;
using WriteOff.Core.Survival;

namespace WriteOff.Core.Trade;

/// <summary>
/// What the dawn screen tells before the day's prices: that the distress call was answered, with the days of supplies
/// the player wakes with, and that the dump tug left a fresh hauler to tow home.
/// </summary>
public static class DawnNews
{
    // A store this close under a whole number of days of use is that many days.
    private const double Rounding = 1e-9;

    /// <summary>The news of <paramref name="night"/>, or nothing after a night with none.</summary>
    public static string Of(Overnight night, Supplies stored, SurvivalTunables daily)
    {
        var lines = new List<string>();
        if (night.Waking == Waking.Rescued)
        {
            lines.Add("Your distress call was answered.");
            var days = Days(stored, daily);
            lines.Add(Wording.Invariant($"You wake with at least {days:0} days of food, water and oxygen."));
        }

        if (night.FreshHauler)
        {
            lines.Add("The dump tug left a fresh hauler in the ring to tow home.");
        }

        return string.Join('\n', lines);
    }

    // The whole days the scarcest store lasts, rounded down so the line never promises more than there is.
    private static double Days(Supplies stored, SurvivalTunables daily)
    {
        var food = stored.FoodKcal / daily.DailyFoodKcal;
        var water = stored.WaterLitres / daily.DailyWaterLitres;
        var oxygen = stored.OxygenKg / daily.DailyOxygenKg;
        return Math.Floor(Math.Min(food, Math.Min(water, oxygen)) + Rounding);
    }
}
