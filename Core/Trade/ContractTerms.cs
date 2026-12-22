using WriteOff.Core.Materials;

namespace WriteOff.Core.Trade;

/// <summary>What one kind of contract asks for: a weight of one grade of one stream, within some days.</summary>
public sealed record ContractTerms
{
    /// <summary>The channel of the stock asked for, a material stream's id.</summary>
    public required string Channel { get; init; }

    public required Grade Grade { get; init; }

    /// <summary>The weight asked for, in kilograms, delivered in one call.</summary>
    public required double Kilograms { get; init; }

    /// <summary>The days from the day of the offer to its last day, which counts.</summary>
    public required int Days { get; init; }

    /// <summary>The least standing the channel's buyer must hold to make the offer, in points.</summary>
    // ASSUMPTION: the GDD names no figure for how much trust a contract takes, so the first kind needs none and the
    // others one clean lot delivered to their buyer.
    public int MinStanding { get; init; }
}
