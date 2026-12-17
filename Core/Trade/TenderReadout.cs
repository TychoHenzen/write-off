using WriteOff.Core.Readouts;
using WriteOff.Core.Sorting;
using WriteOff.Core.Survival;
namespace WriteOff.Core.Trade;
/// <summary>The Tender's call: the credits, the stock up for sale with what it pays, and the Tender's packs.</summary>
public static class TenderReadout
{
    /// <summary>The call on <paramref name="today"/>, with <paramref name="stock"/> up for sale at the board.</summary>
    public static string Of(StationDay today, Stockroom stock, PriceBoard board)
    {
        var worth = stock.Lots.Sum(board.Worth);
        var sale = stock.Lots.Select(lot => Line(lot, board)).DefaultIfEmpty("No sorted stock to sell");
        return string.Join(
            '\n',
            sale.Prepend(Wording.Invariant($"The Tender is here, day {today.Number}. Credits: {today.Credits:#,0} cr"))
                .Append(Wording.Invariant($"Selling all of it pays {worth:#,0} cr"))
                .Concat(board.Supplies.Select(Pack)));
    }

    private static string Line(StockLot lot, PriceBoard board)
    {
        var buyer = board.BuyerOf(lot.Channel).Buyer;
        return Wording.Invariant($"{lot.Kilograms:#,0.#} kg {lot.Name}: {board.Worth(lot):#,0.#} cr from {buyer}");
    }

    private static string Pack(SupplyRate supply) =>
        Wording.Invariant($"A pack of {Wording.Words(supply.Supply)}: {supply.Price:0.0} cr");
}
