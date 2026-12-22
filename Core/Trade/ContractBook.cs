using WriteOff.Core.Sorting;
using WriteOff.Core.Survival;

namespace WriteOff.Core.Trade;

/// <summary>
/// The contracts the Tender offers: it makes one at each call, from the kinds in the trade file in turn, and an offer
/// stands until its deadline. A kind is made the same way every time it comes round, so the book keeps nothing of its
/// own: what the player has filled is on the station's day, and an offer nobody fills just lapses.
/// </summary>
public sealed class ContractBook(TradeTunables trade)
{
    private readonly PriceRelay _relay = new(trade);
    private readonly Standings _standings = new(trade);

    /// <summary>The offers <paramref name="today"/> can still fill, oldest first.</summary>
    public IReadOnlyList<ContractOffer> Open(StationDay today) =>
        [.. Unfilled(today).Where(offer => offer.Deadline >= today.Number)];

    /// <summary>The line for each offer <paramref name="today"/> can still fill, or nothing when none.</summary>
    public string Lines(StationDay today) =>
        string.Join('\n', Open(today).Select(offer => $"Offer: {offer.Text} (sell that much in stock to take it)"));

    /// <summary>What to tell the player of the offers that lapsed unfilled last night, if any did.</summary>
    public string Lapsed(StationDay today) =>
        string.Join(
            '\n',
            Unfilled(today)
                .Where(offer => offer.Deadline == today.Number - 1)
                .Select(offer => $"The Tender's offer of {offer.Text} has lapsed. It cost you nothing"));

    /// <summary>
    /// The offers <paramref name="stock"/> fills on <paramref name="today"/>, each from one lot of its channel and
    /// grade that holds all it asks, and the stock left over.
    /// </summary>
    public ContractDelivery Deliver(StationDay today, Stockroom stock)
    {
        var filled = new List<ContractOffer>();
        var left = stock;
        foreach (var offer in Open(today))
        {
            if (left.Holds(offer.Asked))
            {
                left = left.Without(offer.Asked);
                filled.Add(offer);
            }
        }

        return new ContractDelivery(filled, left);
    }

    private IEnumerable<ContractOffer> Unfilled(StationDay today) =>
        Made(today).Where(offer => !today.FilledOffers.Contains(offer.Day) && _standings.Allows(today, offer.Terms));

    // The offers of the calls from the longest offer's reach back to today.
    private IEnumerable<ContractOffer> Made(StationDay today)
    {
        var from = Math.Max(1, today.Number - trade.Contracts.Offers.Max(terms => terms.Days) - 1);
        return Enumerable.Range(from, today.Number - from + 1).Where(trade.Calls).Select(OfferOn);
    }

    private ContractOffer OfferOn(int day)
    {
        var kinds = trade.Contracts.Offers;
        var terms = kinds[(day - trade.TenderFirstDay) / trade.TenderEveryDays % kinds.Count];
        var asked = new StockLot(terms.Channel, terms.Grade, terms.Kilograms);
        return new ContractOffer(day, terms, _relay.Board(day).Worth(asked) * trade.Contracts.Premium);
    }
}
