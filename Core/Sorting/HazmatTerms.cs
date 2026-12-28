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

    /// <summary>The lot the <paramref name="buyer"/> buys for its offer.</summary>
    public StockLot LotOf(Piece core, HazmatBuyer buyer) => buyer switch
    {
        HazmatBuyer.LicensedHandler => LotOf(core),
        HazmatBuyer.Broker => new StockLot(Channel, null, core.Mass, core.Name)
        {
            Offer = BrokerOffer,
            Buyer = "the broker",
        },
        _ => throw new ArgumentOutOfRangeException(nameof(buyer), buyer, null),
    };

    internal IEnumerable<string> Problems() =>
        TuningChecks.Positive("hazmat.handler_bounty_credits", HandlerBountyCredits)
            .Concat(BrokerShare > 0 ? [] : [$"hazmat.broker_share must be above 0, was {BrokerShare}"]);
}
