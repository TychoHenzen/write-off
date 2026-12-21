using WriteOff.Core.Readouts;
using WriteOff.Core.Sorting;
using WriteOff.Core.Survival;
namespace WriteOff.Core.Trade;
/// <summary>The Tender, the supply freighter that calls every few days: it buys sorted stock, sells supplies.</summary>
public sealed class Tender(TradeTunables trade)
{
    /// <summary>Whether the Tender calls on <paramref name="day"/>.</summary>
    public bool Calls(int day) => trade.Calls(day);

    /// <summary><paramref name="first"/>, the first day, with the credits the player starts with.</summary>
    public StationDay Opening(StationDay first) => first with { Credits = trade.StartingCredits };

    /// <summary>
    /// Sells the stock the station holds and <paramref name="inBay"/>, the stock still in the bay's drop points, each
    /// lot to the one buyer of its channel at <paramref name="board"/>'s prices. It sells nothing on a day the Tender
    /// does not call.
    /// </summary>
    public TradeResult Sell(StationDay today, IEnumerable<StockLot> inBay, PriceBoard board)
    {
        if (!trade.Calls(today.Number))
        {
            return new(today, Away(today));
        }
        var stock = today.Stock.Plus(inBay);
        if (stock.IsEmpty)
        {
            return new(today, "You have no sorted stock to sell");
        }
        var earned = stock.Lots.Sum(board.Worth);
        var paid = Wording.Invariant($"Paid {earned:#,0} cr in all");
        var lines = stock.Lots.Select(lot => Sold(lot, board)).Append(paid);
        return new(today with { Credits = today.Credits + earned, Stock = Stockroom.Empty }, string.Join('\n', lines));
    }

    /// <summary>
    /// Buys one pack of <paramref name="kind"/> at <paramref name="board"/>'s price, when the Tender calls and the
    /// player has the credits.
    /// </summary>
    public TradeResult Buy(StationDay today, SupplyKind kind, PriceBoard board)
    {
        var pack = board.PackOf(kind);
        var name = Wording.Words(kind);
        if (!trade.Calls(today.Number))
        {
            return new(today, Away(today));
        }
        if (today.Credits < pack.Price)
        {
            return new(
                today,
                Wording.Invariant($"A pack of {name} costs {pack.Price:0.0} cr and you hold {today.Credits:#,0} cr"));
        }
        var bought = today with { Credits = today.Credits - pack.Price, Stored = today.Stored.Plus(kind, pack.Pack) };
        return new(bought, Wording.Invariant($"Bought a pack of {name} for {pack.Price:0.0} cr"));
    }

    /// <summary>What to tell the player on a day the Tender does not call, and when it calls next.</summary>
    public string Away(StationDay today) =>
        Wording.Invariant(
            $"The Tender does not call on day {today.Number}. It calls next on day {trade.NextCall(today.Number)}");

    private static string Sold(StockLot lot, PriceBoard board)
    {
        var buyer = board.BuyerOf(lot.Channel).Buyer;
        var worth = board.Worth(lot);
        return Wording.Invariant($"Sold {lot.Kilograms:#,0.#} kg of {lot.Name} to {buyer} for {worth:#,0.#} cr");
    }
}
