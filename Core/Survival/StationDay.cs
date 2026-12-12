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
    /// player has no credits to pay from until the Tender (#134).
    /// </summary>
    public required double FoodSpent { get; init; }

    /// <summary>The same day with the other food chosen: fresh food for ration bricks, or back again.</summary>
    public StationDay WithOtherDiet() =>
        this with { Diet = Diet == Diet.FreshFood ? Diet.RationBricks : Diet.FreshFood };
}
