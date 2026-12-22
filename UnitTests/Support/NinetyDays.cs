using WriteOff.Core.Materials;
using WriteOff.Core.Sorting;
using WriteOff.Core.Survival;
using WriteOff.Core.Trade;

namespace WriteOff.UnitTests.Support;

/// <summary>
/// The scripted run that tunes the upkeep share: 90 days on which the player sells the same haul of sorted stock at
/// each of the Tender's calls, buys the standard pack of each need, and builds every module in the catalogue as soon
/// as the credits allow. The credits that are left go to what the GDD lists besides upkeep and modules.
/// </summary>
internal static class NinetyDays
{
    public const int Length = 90;

    // ASSUMPTION: the player keeps the five days of each need that the station starts with.
    private const int ReserveDays = 5;

    // ASSUMPTION: the player keeps this many credits back for tool repairs and the like before building a module.
    private const double Float = 600;

    // ASSUMPTION: the haul stands in for the wrecks of three days: a plate of copper, a part of electronics, and the
    // bulk metals around them.
    private static readonly StockLot[] Haul =
    [
        new("copper", Grade.A, 16), new("electronics", Grade.B, 7), new("light_alloy", Grade.A, 25),
        new("ferrous", Grade.A, 50),
    ];

    private static readonly SupplyKind[] Needs =
        [SupplyKind.Food, SupplyKind.Water, SupplyKind.Oxygen, SupplyKind.Power, SupplyKind.SuitStock];

    /// <summary>What each of the 90 days took in and spent on upkeep, in order.</summary>
    public static IReadOnlyList<DayLedger> Run()
    {
        var day = Trading.FirstDay();
        var ledger = new List<DayLedger>();
        for (var number = 1; number <= Length; number++)
        {
            var stepped = Step(day);
            ledger.Add(stepped.Entry);
            day = stepped.Next;
        }

        return ledger;
    }

    private static Stepped Step(StationDay day)
    {
        var board = Trading.Relay.Board(day.Number);
        var sold = Trading.Tender.Sell(day, Haul, board).Day;
        var stocked = Needs.Aggregate(sold, (stock, kind) => Restocked(stock, kind, board));
        var built = Enumerable.Range(0, Trading.Modules.Modules.Count).Aggregate(stocked, Built);
        var income = sold.Credits - day.Credits;
        var entry = new DayLedger(day.Number, income, sold.Credits - stocked.Credits, built.Modules.Count);
        return new(new Upkeep(Trading.Shelf.Use(built)).EndDay(built), entry);
    }

    private static StationDay Built(StationDay day, int at)
    {
        var price = Trading.Modules.Modules[at].Price;
        return day.Credits - price >= Float ? Trading.Shelf.Buy(day, at).Day : day;
    }

    // Buys standard packs until the store holds the reserve, or the credits run out.
    private static StationDay Restocked(StationDay day, SupplyKind kind, PriceBoard board)
    {
        var need = SupplyNeed.Of(kind);
        var wanted = need.DailyUse(Trading.Shelf.Use(day)) * ReserveDays;
        if (need.InStore(day.Stored) >= wanted)
        {
            return day;
        }

        var bought = Trading.Tender.Buy(day, board.OptionsOf(kind)[0]).Day;
        return bought == day ? day : Restocked(bought, kind, board);
    }

    private readonly record struct Stepped(StationDay Next, DayLedger Entry);
}
