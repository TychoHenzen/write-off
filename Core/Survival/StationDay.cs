using System.Text.Json.Serialization;
using WriteOff.Core.Sorting;
using WriteOff.Core.Station;
using WriteOff.Core.Trade;

namespace WriteOff.Core.Survival;

/// <summary>One day at the station: the day's number, the stores and the player's morale.</summary>
public sealed record StationDay
{
    /// <summary>The day's number, counting the first day at the station as day 1.</summary>
    public required int Number { get; init; }

    public required Supplies Stored { get; init; }

    /// <summary>The player's morale, in morale points.</summary>
    public required double Morale { get; init; }

    /// <summary>The credits the player holds, which the Tender pays for sorted stock and charges supplies to.</summary>
    public double Credits { get; init; }

    /// <summary>The sorted stock the station holds for the Tender, moved out of the bins by each new wreck.</summary>
    public Stockroom Stock { get; init; } = Stockroom.Empty;

    /// <summary>The battery banks installed in the station, which lengthen its power through the shadow.</summary>
    public int BatteryBanks { get; init; }

    /// <summary>
    /// The same day with one more battery bank installed. It is built from a wreck's part, so it costs no credits.
    /// </summary>
    public StationDay WithBatteryBank() => this with { BatteryBanks = BatteryBanks + 1 };

    /// <summary>The Tender's sales that still weigh on prices, which fall as the player floods a buyer.</summary>
    public IReadOnlyList<StreamSale> Sales { get; init; } = [];

    /// <summary>The days of the calls whose contract offers the player has filled.</summary>
    public IReadOnlyList<int> FilledOffers { get; init; } = [];

    /// <summary>How far each buyer that has had a clean lot trusts the player, which gates its contracts.</summary>
    public IReadOnlyList<BuyerStanding> Standing { get; init; } = [];

    /// <summary>The ids of the self-sufficiency modules the station has built, one of each at most.</summary>
    public IReadOnlyList<string> Modules { get; init; } = [];

    /// <summary>Whether the shredder is switched on for the night, once the station has built one.</summary>
    public bool ShredderOn { get; init; } = true;

    /// <summary>Whether the station has built the shredder and it is switched on, so it runs tonight.</summary>
    [JsonIgnore]
    public bool ShredderRuns => ShredderOn && Modules.Contains(ShredderTunables.Id);

    /// <summary>The same day with <paramref name="lots"/> added to the sorted stock the station holds.</summary>
    public StationDay Stowed(IEnumerable<StockLot> lots) => this with { Stock = Stock.Plus(lots) };

    /// <summary>The same day after a flight burned <paramref name="kilograms"/> of the shuttle's fuel.</summary>
    public StationDay Flown(double kilograms) => this with { Stored = Stored.Burned(kilograms) };
}
