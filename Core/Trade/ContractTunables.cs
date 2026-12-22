using WriteOff.Core.Tuning;

namespace WriteOff.Core.Trade;

/// <summary>The contracts the Tender offers and what they pay, the <c>contracts</c> part of the trade file.</summary>
public sealed record ContractTunables
{
    /// <summary>What an offer pays, as a multiple of the buyer's price for the same stock on the offer's day.</summary>
    // ASSUMPTION: the GDD sets no price for a contract, so it pays 60% over the market, which no drift can undo.
    public required double Premium { get; init; }

    /// <summary>The kinds of contract the Tender offers, one at each call, in turn.</summary>
    public required IReadOnlyList<ContractTerms> Offers { get; init; }

    /// <summary>The problems of the part, given the <paramref name="drift"/> of the prices.</summary>
    public IEnumerable<string> Problems(double drift) =>
        TuningChecks.Positive("contracts.premium", Premium)
            .Concat(Offers.Count > 0 ? [] : ["contracts.offers must list at least one offer"])
            .Concat(Premium * (1 - drift) >= 1 + drift ? [] : ["contracts.premium must beat the market at any drift"])
            .Concat(Offers.SelectMany(Problems));

    private static IEnumerable<string> Problems(ContractTerms offer) =>
        TuningChecks.Positive($"contracts.offers.{offer.Channel}.kilograms", offer.Kilograms)
            .Concat(TuningChecks.Positive($"contracts.offers.{offer.Channel}.days", offer.Days))
            .Concat(offer.MinStanding >= 0
                ? []
                : [$"contracts.offers.{offer.Channel}.min_standing must not be below 0, was {offer.MinStanding}"]);
}
