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

    /// <summary>The lot the selected buyer buys for one reactor core.</summary>
    public StockLot LotOf(Piece core, HazmatBuyer buyer) => new(Channel, null, core.Mass, core.Name)
    {
        Offer = buyer == HazmatBuyer.Broker ? BrokerOffer : HandlerBountyCredits,
        Buyer = buyer == HazmatBuyer.Broker ? "the broker" : "the licensed handler",
    };

    internal IEnumerable<string> Problems() =>
        TuningChecks.Positive("hazmat.handler_bounty_credits", HandlerBountyCredits)
            .Concat(BrokerShare > 0 ? [] : [$"hazmat.broker_share must be above 0, was {BrokerShare}"]);
}
