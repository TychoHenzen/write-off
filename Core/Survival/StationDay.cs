using WriteOff.Core.Sorting;
namespace WriteOff.Core.Survival;

/// <summary>One day at the station: the day's number, the stores, the player's morale and what they eat.</summary>
public sealed record StationDay
{
    /// <summary>The day's number, counting the first day at the station as day 1.</summary>
    public required int Number { get; init; }

    public required Supplies Stored { get; init; }

    /// <summary>The player's morale, in morale points.</summary>
    public required double Morale { get; init; }

    /// <summary>What the player eats through the day.</summary>
    public required Diet Diet { get; init; }

    /// <summary>
    /// What the food of the days gone has cost, in credits. It is a running total and not a balance, because the
    /// Tender sells the food for credits and the day's diet adds only to this tally.
    /// </summary>
    public required double FoodSpent { get; init; }

    /// <summary>The credits the player holds, which the Tender pays for sorted stock and charges supplies to.</summary>
    // ASSUMPTION: the food of the day is not paid from the credits, because #133 sets the diet cost as a tally only.
    public double Credits { get; init; }

    /// <summary>The sorted stock the station holds for the Tender, moved out of the bins by each new wreck.</summary>
    public Stockroom Stock { get; init; } = Stockroom.Empty;

    /// <summary>The battery banks installed in the station, which lengthen its power through the shadow.</summary>
    public int BatteryBanks { get; init; }

    /// <summary>
    /// The same day with one more battery bank installed. It is built from a wreck's part, so it costs no credits.
    /// </summary>
    public StationDay WithBatteryBank() => this with { BatteryBanks = BatteryBanks + 1 };

    /// <summary>The same day with <paramref name="lots"/> added to the sorted stock the station holds.</summary>
    public StationDay Stowed(IEnumerable<StockLot> lots) => this with { Stock = Stock.Plus(lots) };

    /// <summary>The same day after a flight burned <paramref name="kilograms"/> of the shuttle's fuel.</summary>
    public StationDay Flown(double kilograms) => this with { Stored = Stored.Burned(kilograms) };

    /// <summary>The same day with the other food chosen: fresh food for ration bricks, or back again.</summary>
    public StationDay WithOtherDiet() =>
        this with { Diet = Diet == Diet.FreshFood ? Diet.RationBricks : Diet.FreshFood };
}
