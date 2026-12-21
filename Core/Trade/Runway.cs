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
    /// The most whole days <paramref name="today"/>'s stores last, when what the stores fall short of is bought the
    /// cheapest way at <paramref name="board"/>'s prices with the credits on hand. Stock waiting for the Tender does
    /// not count.
    /// </summary>
    // ASSUMPTION: fuel and medical treatments are left out, because no day uses them up.
    public int Days(StationDay today, PriceBoard board)
    {
        var days = 0;
        while (Cost(today.Stored, days + 1, board) <= today.Credits)
        {
            days++;
        }

        return days;
    }

    // What buying what the stores lack for this many days costs.
    private double Cost(Supplies stored, int days, PriceBoard board) =>
        board.Needs.Sum(kind => Cheapest(Missing(kind, stored, days), board.OptionsOf(kind)));

    private double Missing(SupplyKind kind, Supplies stored, int days)
    {
        var need = SupplyNeed.Of(kind);
        return (days * need.DailyUse(daily)) - need.InStore(stored);
    }

    // As many of the pack that is cheapest per unit as fit whole, and then the cheapest way to cover the rest.
    private static double Cheapest(double missing, IReadOnlyList<SupplyRate> options)
    {
        if (missing <= 0)
        {
            return 0;
        }

        var bulk = options.MinBy(option => option.Price / option.Pack)!;
        var whole = Math.Floor((missing / bulk.Pack) + Rounding);
        var rest = missing - (whole * bulk.Pack);
        return (whole * bulk.Price) + options.Min(option => Packs(rest, option));
    }

    private static double Packs(double missing, SupplyRate pack) =>
        Math.Max(0, Math.Ceiling((missing / pack.Pack) - Rounding)) * pack.Price;
}
