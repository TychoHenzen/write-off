using WriteOff.Core.Readouts;
using WriteOff.Core.Sorting;

namespace WriteOff.Core.Trade;

/// <summary>A contract the Tender offered on a call: stock to deliver by a day, at a price fixed then.</summary>
/// <param name="Day">The day of the call that made the offer, which names it.</param>
/// <param name="Terms">What the offer asks for.</param>
/// <param name="Pays">What the offer pays on delivery, in credits.</param>
public sealed record ContractOffer(int Day, ContractTerms Terms, double Pays)
{
    /// <summary>The last day the offer can be filled on.</summary>
    public int Deadline => Day + Terms.Days;

    /// <summary>The stock the offer asks for.</summary>
    public StockLot Asked => new(Terms.Channel, Terms.Grade, Terms.Kilograms);

    /// <summary>The offer in words, such as "200 kg of light alloy, grade A for 1,200 cr, by day 9".</summary>
    public string Text =>
        Wording.Invariant($"{Terms.Kilograms:#,0.#} kg of {Asked.Name} for {Pays:#,0} cr, by day {Deadline}");
}
