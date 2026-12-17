using WriteOff.Core.Survival;
namespace WriteOff.Core.Trade;
/// <summary>
/// The night screen's headline number: how many days the station's stores and cash last without a single sale.
/// </summary>
public sealed class Runway(SurvivalTunables daily)
{
    // A shortfall within this many packs of a whole number is that whole number, so rounding does not buy a pack.
    private const double Rounding = 1e-9;

    /// <summary>
    /// The most whole days <paramref name="today"/>'s stores last, when what the stores fall short of is bought at
    /// <paramref name="board"/>'s prices with the credits on hand. Stock waiting for the Tender does not count.
    /// </summary>
    // ASSUMPTION: fuel is left out, because a day does not use it up the way it does food, water and oxygen.
    public int Days(StationDay today, PriceBoard board)
    {
        var days = 0;
        while (Cost(today.Stored, days + 1, board) <= today.Credits)
        {
            days++;
        }
        return days;
    }

    // What buying the packs that the stores lack for this many days costs. A pack is one day's use or part of one.
    private double Cost(Supplies stored, int days, PriceBoard board) =>
        Packs(days * daily.DailyFoodKcal - stored.FoodKcal, board.PackOf(SupplyKind.Food))
        + Packs((days * daily.DailyWaterLitres) - stored.WaterLitres, board.PackOf(SupplyKind.Water))
        + Packs((days * daily.DailyOxygenKg) - stored.OxygenKg, board.PackOf(SupplyKind.Oxygen));

    private static double Packs(double missing, SupplyRate pack) =>
        missing <= 0 ? 0 : Math.Ceiling((missing / pack.Pack) - Rounding) * pack.Price;
}
