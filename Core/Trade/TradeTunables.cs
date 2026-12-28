using WriteOff.Core.Materials;
using WriteOff.Core.Sorting;
using WriteOff.Core.Survival;
using WriteOff.Core.Tuning;
namespace WriteOff.Core.Trade;
/// <summary>When the Tender calls and what it buys and sells, read from <c>Data/trade.json</c>.</summary>
public sealed record TradeTunables : ITunables
{
    /// <summary>The day of the Tender's first call. The GDD sets only the spacing, so #134 sets 3.</summary>
    public required int TenderFirstDay { get; init; }

    /// <summary>The days between the Tender's calls. The GDD says 3 (docs/GDD.md:84).</summary>
    public required int TenderEveryDays { get; init; }

    /// <summary>The credits the player starts with.</summary>
    // ASSUMPTION: the GDD sets no starting cash, so the player starts with about two days of supplies in credits.
    public required double StartingCredits { get; init; }

    /// <summary>How long the notice of a sale or a purchase stays on the screen, in seconds of play.</summary>
    public required double NoticeSeconds { get; init; }

    /// <summary>How far a price drifts from its base each day, as a share of the base, from 0 to 1.</summary>
    public required double Drift { get; init; }

    /// <summary>The seed of the price relay's drift.</summary>
    public required int DriftSeed { get; init; }

    public required GradePrices GradePrices { get; init; }

    /// <summary>The worst grade that counts as clean: a lot of it or better raises its buyer's standing.</summary>
    // ASSUMPTION: the GDD says buyers trust "clean, consistent grades" without a grade, so only grade A counts.
    public required Grade CleanGrade { get; init; }

    /// <summary>How selling a great deal of one stream in one call lowers its buyer's price.</summary>
    public required MarketTunables Market { get; init; }

    /// <summary>What the broker pays for a data core, which the Tender sells for the player.</summary>
    public required BrokerTerms Broker { get; init; }

    /// <summary>What the licensed handler and broker offer for hazardous salvage.</summary>
    public required HazmatTerms Hazmat { get; init; }

    /// <summary>The contracts the Tender offers.</summary>
    public required ContractTunables Contracts { get; init; }

    /// <summary>The one buyer of each channel, with its base price.</summary>
    public required IReadOnlyList<BuyerRate> Buyers { get; init; }

    /// <summary>The Tender's options for each need with their base prices, the standard option of each first.</summary>
    public required IReadOnlyList<SupplyRate> Supplies { get; init; }

    /// <summary>Whether the Tender calls on <paramref name="day"/>.</summary>
    public bool Calls(int day) => day >= TenderFirstDay && (day - TenderFirstDay) % TenderEveryDays == 0;

    /// <summary>The first day from <paramref name="day"/> on that the Tender calls.</summary>
    public int NextCall(int day)
    {
        var late = Math.Max(day - TenderFirstDay, 0);
        return Math.Max(day, TenderFirstDay) + ((TenderEveryDays - (late % TenderEveryDays)) % TenderEveryDays);
    }

    public IEnumerable<string> Problems() =>
        TuningChecks.Positive("tender_first_day", TenderFirstDay)
            .Concat(TuningChecks.Positive("tender_every_days", TenderEveryDays))
            .Concat(TuningChecks.Positive("starting_credits", StartingCredits))
            .Concat(TuningChecks.Positive("notice_seconds", NoticeSeconds))
            .Concat(TuningChecks.Positive("drift", Drift))
            .Concat(Drift < 1 ? [] : [$"drift must be below 1, was {Drift}"])
            .Concat(Market.Problems())
            .Concat(Broker.Problems())
            .Concat(Hazmat.Problems())
            .Concat(Contracts.Problems(Drift))
            .Concat(Contracts.Offers.Where(offer => Buyers.All(buyer => buyer.Channel != offer.Channel))
                .Select(offer => $"contracts.offers names {offer.Channel}, which no buyer takes"))
            .Concat(TuningChecks.Repeated("buyers", Buyers.Select(buyer => buyer.Channel)))
            .Concat(TuningChecks.Repeated("supplies", Supplies.Select(supply => $"{supply.Supply} {supply.Name}")))
            .Concat(Buyers.SelectMany(buyer => TuningChecks.Positive($"buyers.{buyer.Channel}.price", buyer.Price)))
            .Concat(Supplies.SelectMany(Problems))
            .Concat(Enum.GetValues<SupplyKind>()
                .Where(kind => Supplies.Count(supply => supply.Supply == kind) < 2)
                .Select(kind => $"supplies must list {kind} at least twice, so the player has a choice"));

    private static IEnumerable<string> Problems(SupplyRate supply) =>
        TuningChecks.Positive($"supplies.{supply.Supply}.pack", supply.Pack)
            .Concat(TuningChecks.Positive($"supplies.{supply.Supply}.price", supply.Price));
}
