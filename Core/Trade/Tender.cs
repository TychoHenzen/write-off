using WriteOff.Core.Readouts;
using WriteOff.Core.Sorting;
using WriteOff.Core.Survival;
namespace WriteOff.Core.Trade;
/// <summary>The Tender, the supply freighter that calls every few days: it buys sorted stock, sells supplies.</summary>
public sealed class Tender(TradeTunables trade)
{
    private readonly ContractBook _contracts = new(trade);
    private readonly Market _market = new(trade.Market);
    private readonly Standings _standings = new(trade);

    /// <summary>Whether the Tender calls on <paramref name="day"/>.</summary>
    public bool Calls(int day) => trade.Calls(day);

    /// <summary>The stock priced for <paramref name="buyer"/>, including cores already stored at the station.</summary>
    public Stockroom HazmatForBuyer(Stockroom stock, HazmatBuyer buyer) => trade.Hazmat.ForBuyer(stock, buyer);

    /// <summary><paramref name="first"/>, the first day, with the credits the player starts with.</summary>
    public StationDay Opening(StationDay first) => first with { Credits = trade.StartingCredits };

    /// <summary>
    /// Sells the stock the station holds and <paramref name="inBay"/>, the stock still in the bay's drop points: it
    /// fills the open contract offers the stock covers, and sells the rest, each lot to the one buyer of its channel at
    /// <paramref name="board"/>'s prices. What it sells to a buyer pushes that buyer's price down for a week. It sells
    /// nothing on a day the Tender does not call.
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
        var delivery = _contracts.Deliver(today, stock);
        var lots = delivery.Remaining.Lots;
        var earned = lots.Sum(board.Worth) + delivery.Pays;
        var paid = Wording.Invariant($"Paid {earned:#,0} cr in all");
        var lines = delivery.Filled.Select(Filled).Concat(lots.Select(lot => Sold(lot, board))).Append(paid);
        return new(After(today, delivery, earned), string.Join('\n', lines));
    }

    /// <summary>
    /// Buys one pack of <paramref name="option"/>, when the Tender calls and the player has the credits.
    /// </summary>
    public TradeResult Buy(StationDay today, SupplyRate option)
    {
        var name = $"{option.Name} ({SupplyNeed.Of(option.Supply).Label.ToLowerInvariant()})";
        if (!trade.Calls(today.Number))
        {
            return new(today, Away(today));
        }

        if (today.Credits < option.Price)
        {
            return new(
                today,
                Wording.Invariant($"{name} costs {option.Price:0.0} cr and you hold {today.Credits:#,0} cr"));
        }

        var bought = today with { Credits = today.Credits - option.Price, Stored = option.AddedTo(today.Stored) };
        return new(bought, Wording.Invariant($"Bought {name} for {option.Price:0.0} cr"));
    }

    /// <summary>What to tell the player on a day the Tender does not call, and when it calls next.</summary>
    public string Away(StationDay today) =>
        Wording.Invariant(
            $"The Tender does not call on day {today.Number}. It calls next on day {trade.NextCall(today.Number)}");

    private StationDay After(StationDay today, ContractDelivery delivery, double earned) =>
        today with
        {
            Credits = today.Credits + earned,
            Morale = today.Morale + delivery.Remaining.Lots.Sum(lot => lot.Morale),
            Stock = Stockroom.Empty,
            Sales = _market.Recorded(today.Sales, today.Number, delivery.Remaining.Lots),
            FilledOffers = [.. today.FilledOffers, .. delivery.Filled.Select(offer => offer.Day)],
            Standing = _standings.After(today.Standing, delivery.Delivered),
        };

    private static string Filled(ContractOffer offer) =>
        Wording.Invariant($"Filled the offer of {offer.Text}: paid {offer.Pays:#,0} cr");

    private static string Sold(StockLot lot, PriceBoard board)
    {
        var buyer = board.BuyerNameOf(lot);
        var worth = board.Worth(lot);
        if (lot.Morale > 0)
        {
            var home = Wording.Invariant($"Sent {lot.Part} home with care, and {buyer} paid {worth:#,0.#} cr");
            return Wording.Invariant($"{home}. Morale rises by {lot.Morale:0.#}");
        }

        return Wording.Invariant($"Sold {lot.Kilograms:#,0.#} kg of {lot.Name} to {buyer} for {worth:#,0.#} cr");
    }
}
