using System.Collections.Generic;
using System.Linq;
using WriteOff.Core.Sorting;
using WriteOff.Core.Survival;
using WriteOff.Core.Trade;

namespace WriteOff.Game.Bay;

/// <summary>The exact, unrounded inputs behind the visible settlement quote.</summary>
internal sealed record TenderQuote(
    StationDay Today,
    IReadOnlyList<StockLot> InBay,
    HazmatBuyer Buyer,
    PriceBoard Board,
    IReadOnlyList<ContractOffer> Offers)
{
    public Stockroom Stock => Today.Stock.Plus(InBay);

    public bool Matches(TenderQuote other) =>
        Today.Number == other.Today.Number &&
        Today.Credits == other.Today.Credits &&
        Buyer == other.Buyer &&
        SameStock(other) &&
        SameRates(other);

    private bool SameStock(TenderQuote other) =>
        Today.Stock.Lots.SequenceEqual(other.Today.Stock.Lots) && InBay.SequenceEqual(other.InBay);

    private bool SameRates(TenderQuote other) =>
        Board.Grades == other.Board.Grades &&
        Board.Buyers.SequenceEqual(other.Board.Buyers) &&
        Offers.SequenceEqual(other.Offers);
}
