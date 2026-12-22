using WriteOff.Core.Survival;
using WriteOff.Core.Trade;

namespace WriteOff.Core.Station;

/// <summary>A module the Tender sells: it makes some of a need at the station, and takes stock to run.</summary>
public sealed record StationModule
{
    // A payback within this many days of a whole number is that whole number, so rounding does not add a day.
    private const double Rounding = 1e-9;

    /// <summary>The name the save keeps the module by.</summary>
    public required string Id { get; init; }

    /// <summary>What the catalogue calls the module.</summary>
    public required string Name { get; init; }

    /// <summary>The need the module makes some of: food, water or oxygen.</summary>
    public required SupplyKind Supply { get; init; }

    /// <summary>What the Tender charges for the module once, in credits.</summary>
    public required double Price { get; init; }

    /// <summary>The share of a day's use of the need that the module makes itself, from 0 to 1.</summary>
    public required double Saves { get; init; }

    /// <summary>The kits of suit and tool stock a day takes to run it: filters, membranes and seed stock.</summary>
    public required double RunningKits { get; init; }

    /// <summary><paramref name="daily"/> as it is at a station that runs this module.</summary>
    public SurvivalTunables Runs(SurvivalTunables daily)
    {
        var kept = 1 - this.Saves;
        var running = daily with { DailySuitKits = daily.DailySuitKits + this.RunningKits };
        return this.Supply switch
        {
            SupplyKind.Food => running with { DailyFoodKcal = daily.DailyFoodKcal * kept },
            SupplyKind.Water => running with { DailyWaterLitres = daily.DailyWaterLitres * kept },
            _ => running with { DailyOxygenKg = daily.DailyOxygenKg * kept },
        };
    }

    /// <summary>
    /// The whole days the module takes to pay for itself at <paramref name="board"/>'s prices: its price divided by
    /// what it saves each day of the need's standard option, less what its stock costs, rounded up. It is null when
    /// the stock costs as much as the module saves.
    /// </summary>
    public int? PaybackDays(SurvivalTunables daily, PriceBoard board)
    {
        var made = this.Saves * SupplyNeed.Of(this.Supply).DailyUse(daily) * UnitPrice(this.Supply, board);
        var stock = this.RunningKits * UnitPrice(SupplyKind.SuitStock, board);
        var net = made - stock;
        return net > 0 ? (int)Math.Ceiling((this.Price / net) - Rounding) : null;
    }

    // What one unit of the standard option of the need costs.
    private static double UnitPrice(SupplyKind kind, PriceBoard board)
    {
        var standard = board.OptionsOf(kind)[0];
        return standard.Price / standard.Pack;
    }
}
