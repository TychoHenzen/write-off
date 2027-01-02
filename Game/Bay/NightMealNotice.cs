using WriteOff.Core.Survival;
using WriteOff.Core.Trade;

namespace WriteOff.Game.Bay;

internal static class NightMealNotice
{
    public static string Of(StationDay today, TradeTunables trade)
    {
        var meal = today.Stored.NextMeal.ToString().ToLowerInvariant();
        return today.Stored.FoodKcal > 0
            ? $"Meal planned: {meal} food. The Tender {(trade.Calls(today.Number) ? "calls today" : "is away")}."
            : "No food is in stock to cook.";
    }
}
