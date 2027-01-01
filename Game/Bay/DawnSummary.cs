using WriteOff.Core.Readouts;
using WriteOff.Core.Survival;

namespace WriteOff.Game.Bay;

internal static class DawnSummary
{
    public static string Of(StationDay before, StationDay after, int sleepHours)
    {
        var food = before.Stored.FoodKcal - after.Stored.FoodKcal;
        var water = before.Stored.WaterLitres - after.Stored.WaterLitres;
        var oxygen = before.Stored.OxygenKg - after.Stored.OxygenKg;
        var power = before.Stored.PowerKwh - after.Stored.PowerKwh;
        var rest = sleepHours < 8 ? "Short night: you start tired." : "Full night: you wake rested.";
        var foodUsed = Wording.Invariant($"{food:#,0} kcal food");
        var waterUsed = Wording.Invariant($"{water:#,0.#} L water");
        var oxygenUsed = Wording.Invariant($"{oxygen:#,0.#} kg oxygen");
        var powerUsed = Wording.Invariant($"{power:#,0.#} kWh power");
        return $"{rest}\nUsed {foodUsed}, {waterUsed}, {oxygenUsed} and {powerUsed}.";
    }
}
