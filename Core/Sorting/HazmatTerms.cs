using WriteOff.Core.Ships;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Sorting;

/// <summary>What the licensed handler pays for a reactor core and how much more the broker offers.</summary>
public sealed record HazmatTerms
{
    /// <summary>The hazardous salvage channel.</summary>
    public const string Channel = "hazmat";

    /// <summary>What the licensed handler pays for one reactor core, in credits.</summary>
    public required double HandlerBountyCredits { get; init; }

    /// <summary>The share by which the broker's offer beats the handler's bounty.</summary>
    public required double BrokerShare { get; init; }

    /// <summary>What the broker offers for one reactor core, in credits.</summary>
    public double BrokerOffer => HandlerBountyCredits * (1 + BrokerShare);

    /// <summary>The lot the licensed handler buys for its bounty.</summary>
    public StockLot LotOf(Piece core) => new(Channel, null, core.Mass, core.Name)
    {
        Offer = HandlerBountyCredits,
        Buyer = "the licensed handler",
    };

    /// <summary>The offer the selected hazmat buyer makes for <paramref name="lot"/>.</summary>
    public StockLot ForBuyer(StockLot lot, HazmatBuyer buyer) => lot with
    {
        Offer = buyer == HazmatBuyer.Broker ? BrokerOffer : HandlerBountyCredits,
        Buyer = $"the {BuyerName(buyer)}",
    };

    /// <summary>The selected buyer's name.</summary>
    public static string BuyerName(HazmatBuyer buyer) =>
        buyer == HazmatBuyer.Broker ? "broker" : "licensed handler";

    /// <summary>The lots in <paramref name="stock"/>, with the selected offer for every reactor core.</summary>
    public Stockroom ForBuyer(Stockroom stock, HazmatBuyer buyer) =>
        new() { Lots = [.. stock.Lots.Select(lot => lot.Channel == Channel ? ForBuyer(lot, buyer) : lot)] };

    internal IEnumerable<string> Problems() =>
        TuningChecks.Positive("hazmat.handler_bounty_credits", HandlerBountyCredits)
            .Concat(BrokerShare > 0 ? [] : [$"hazmat.broker_share must be above 0, was {BrokerShare}"]);
}
