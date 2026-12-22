using WriteOff.Core.Sorting;

namespace WriteOff.Core.Trade;

/// <summary>What the stock of a sale does for the open offers: the offers it fills, and the stock they leave.</summary>
/// <param name="Filled">The offers the stock filled.</param>
/// <param name="Remaining">The stock left to sell on the market.</param>
public sealed record ContractDelivery(IReadOnlyList<ContractOffer> Filled, Stockroom Remaining)
{
    /// <summary>What the filled offers pay together, in credits.</summary>
    public double Pays => Filled.Sum(offer => offer.Pays);

    /// <summary>Every lot the sale hands to a buyer: the lots the filled offers asked for, and the lots sold.</summary>
    public IEnumerable<StockLot> Delivered => Filled.Select(offer => offer.Asked).Concat(Remaining.Lots);
}
