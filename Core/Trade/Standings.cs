using WriteOff.Core.Sorting;
using WriteOff.Core.Survival;

namespace WriteOff.Core.Trade;

/// <summary>
/// What the buyers think of the player: a buyer trusts the player more with each clean lot delivered to it, and the
/// contracts of a buyer open to the player only once that trust is high enough (docs/GDD.md:491).
/// </summary>
public sealed class Standings(TradeTunables trade)
{
    /// <summary>The standing <paramref name="buyer"/> holds on <paramref name="today"/>, in points.</summary>
    public static int Of(StationDay today, string buyer) =>
        today.Standing.Where(held => held.Buyer == buyer).Sum(held => held.Points);

    /// <summary>Whether the buyer of <paramref name="terms"/>' channel trusts the player enough to offer it.</summary>
    public bool Allows(StationDay today, ContractTerms terms) =>
        Of(today, BuyerOf(terms.Channel)) >= terms.MinStanding;

    /// <summary>
    /// <paramref name="held"/> with a point added to a buyer for each of <paramref name="delivered"/>'s lots that is
    /// clean, meaning its grade is the clean grade or better.
    /// </summary>
    public IReadOnlyList<BuyerStanding> After(IEnumerable<BuyerStanding> held, IEnumerable<StockLot> delivered) =>
    [
        .. held.Concat(delivered.Where(Clean).Select(lot => new BuyerStanding(BuyerOf(lot.Channel), 1)))
            .GroupBy(standing => standing.Buyer)
            .Select(standing => new BuyerStanding(standing.Key, standing.Sum(each => each.Points))),
    ];

    private bool Clean(StockLot lot) => lot.Grade <= trade.CleanGrade;

    private string BuyerOf(string channel) => trade.Buyers.Single(buyer => buyer.Channel == channel).Buyer;
}
