using System.Linq;
using WriteOff.Core.Controls;
using WriteOff.Core.Power;
using WriteOff.Core.Sorting;
using WriteOff.Core.Station;
using WriteOff.Core.Survival;
using WriteOff.Core.Trade;
using WriteOff.Game.Common;
using WriteOff.Game.Hud;

namespace WriteOff.Game.Bay;

/// <summary>
/// The pages of the day: the night screen, the dawn's price board, the Tender's call and its supply screen, with the
/// keys each answers to.
/// </summary>
public sealed class DayPages(TradeTunables trade, Catalogue catalogue, ControlBindings controls)
{
    private readonly TenderPages _tenderPages = new(trade, catalogue, controls);
    private readonly ContractBook _contracts = new(trade);
    private readonly StationPower _power = new(DataFiles.Load<PowerTunables>("power.json"));

    internal TenderQuote Quote(StationDay today, System.Collections.Generic.IReadOnlyList<StockLot> inBay,
        HazmatBuyer buyer) => new(today, inBay, buyer, Board(today), _contracts.Open(today));

    /// <summary>The price board of <paramref name="today"/>, with the prices its buyers have been flooded to.</summary>
    public PriceBoard Board(StationDay today) => _tenderPages.Board(today);

    /// <summary>
    /// The night screen of <paramref name="today"/>: the runway as its headline, with station needs and day details
    /// separated into cards.
    /// </summary>
    public PageText Night(StationDay today)
    {
        var runway = new Runway(catalogue.Use(today)).Days(today, Board(today));
        var night = $"{_power.Line(today.BatteryBanks)}\n{NightReadout.Of(today, trade)}";
        return new PageText(NightReadout.Headline(runway), night)
        {
            Actions = [new(UiActions.ReviewFinds, "Review finds"), new(UiActions.Cook, "Cook next meal"),
                new(UiActions.ShortSleep, "Sleep 4 hours"),
                new(UiActions.FullSleep, "Sleep 8 hours"), new(UiActions.PriceBoard, "Price board"),
                new(UiActions.OpenSupplies, trade.Calls(today.Number) ? "Supplies" : "Supplies (Tender away)",
                    trade.Calls(today.Number)), new(UiActions.ClosePage, "Cancel")],
            Cards = new NightCards(catalogue, _power, trade).Of(today, Board(today)),
        };
    }

    /// <summary>The dawn of <paramref name="today"/>: the day's prices, and the keys that put them away.</summary>
    public PageText Dawn(StationDay today)
    {
        var board = Board(today);
        var call = trade.Calls(today.Number)
            ? "Tender calls today"
            : $"Tender next calls day {trade.NextCall(today.Number)}";
        return new PageText($"Dawn, day {today.Number}", call) with
        {
            Actions = [new(UiActions.EndDay, "Start the day"), new(UiActions.RingMap, "Ring scan"),
                new(UiActions.PriceBoard, "Buyers' price board"),
                new(UiActions.OpenTender, trade.Calls(today.Number) ? "Tender" : "Tender (away)",
                    trade.Calls(today.Number)),
                new(UiActions.OpenSupplies, trade.Calls(today.Number) ? "Buy supplies" : "Supplies (Tender away)",
                    trade.Calls(today.Number)), new(UiActions.ClosePage, "Close")],
            Cards = new HabReadoutCards(catalogue).Of(today, board),
        };
    }

    public PageText Prices(StationDay today)
        => DayPricePage.Of(today, Board(today), trade);

    /// <summary>The dawn of <paramref name="today"/>, with the news of <paramref name="night"/> on top.</summary>
    public PageText Dawn(StationDay today, Overnight night, string summary = "")
    {
        var news = DawnNews.Of(night, today.Stored, catalogue.Use(today));
        return Dawn(today) with { Notice = Joined(summary, news, _contracts.Lapsed(today)) };
    }

    /// <summary>The Tender's call, with the bay and store stock priced for <paramref name="buyer"/>.</summary>
    public PageText Tender(
        StationDay today, System.Collections.Generic.IEnumerable<StockLot> inBay, HazmatBuyer buyer) =>
        _tenderPages.Tender(today, inBay, buyer);

    /// <summary>The supply screen of <paramref name="today"/>, with <paramref name="cursor"/> on an option.</summary>
    public PageText Supplies(StationDay today, SupplyCursor cursor)
    {
        return _tenderPages.Supplies(today, cursor);
    }

    /// <summary>The catalogue on <paramref name="today"/>, with <paramref name="cursor"/> on a module.</summary>
    public PageText Catalogue(StationDay today, int cursor)
    {
        return _tenderPages.Catalogue(today, cursor);
    }

    public string Cook(StationDay today) => NightMealNotice.Of(today, trade);

    private static string Joined(params string[] texts) => string.Join('\n', texts.Where(text => text.Length > 0));
}
