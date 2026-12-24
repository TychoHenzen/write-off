using WriteOff.Core.Ships;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Sorting;

/// <summary>What the broker pays for a data core, read from <c>Data/trade.json</c>. It asks no questions.</summary>
public sealed record BrokerTerms
{
    /// <summary>The channel of the data cores that wait for the broker.</summary>
    public const string Channel = "data_core";

    /// <summary>What the broker offers for a core nobody has read, in credits.</summary>
    // ASSUMPTION: every sealed core is offered the same, because nothing yet says what one ship's records are worth.
    public required double SealedCredits { get; init; }

    /// <summary>The share of that the broker offers for a core that was read, from 0 to 1.</summary>
    public required double OpenedShare { get; init; }

    /// <summary>What the broker offers for <paramref name="core"/>, in credits.</summary>
    public double Offer(Part core) => core.Opened ? SealedCredits * OpenedShare : SealedCredits;

    /// <summary>The lot of one core waiting for the broker, priced at the broker's offer for it.</summary>
    public StockLot LotOf(Piece core) => new(Channel, null, core.Mass, core.Name) { Offer = Offer(core.Parts[0]) };

    internal IEnumerable<string> Problems() =>
        TuningChecks.Positive("broker.sealed_credits", SealedCredits)
            .Concat(OpenedShare is > 0 and < 1 ? [] : [$"broker.opened_share must be from 0 to 1, was {OpenedShare}"]);
}
