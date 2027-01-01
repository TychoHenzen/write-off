using System.Linq;
using Godot;
using WriteOff.Core.Controls;
using WriteOff.Core.Power;
using WriteOff.Core.Readouts;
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

    /// <summary>The price board of <paramref name="today"/>, with the prices its buyers have been flooded to.</summary>
    public PriceBoard Board(StationDay today) => _tenderPages.Board(today);

    /// <summary>
    /// The night screen of <paramref name="today"/>: the runway as its headline, with station needs and day details
    /// separated into cards.
    /// </summary>
    public PageText Night(StationDay today)
    {
        var runway = new Runway(catalogue.Use(today)).Days(today, Board(today));
        var hints = new[] { Hint(UiActions.EndDay, "sleep until dawn"), Hint(UiActions.PriceBoard, "today's prices") };
        var night = $"{_power.Line(today.BatteryBanks)}\n{NightReadout.Of(today, trade)}";
        var cards = Board(today).Needs.Select(kind => NeedCard(kind, today)).ToList();
        cards.Insert(0, new PageCard("Station", string.Join('\n', NightReadout.Of(today, trade).Split('\n').Skip(1))));
        var powerAt = cards.FindIndex(card => card.Heading == "Power");
        cards[powerAt] = cards[powerAt] with { Details = $"{cards[powerAt].Details}\n{_power.Line(today.BatteryBanks)}" };
        return new PageText(NightReadout.Headline(runway), $"{night}\n\n{string.Join("   ", hints)}")
        {
            Actions = [new(UiActions.EndDay, "Sleep until dawn"), new(UiActions.PriceBoard, "Price board"),
                new(UiActions.OpenSupplies, trade.Calls(today.Number) ? "Supplies" : "Supplies (Tender away)",
                    trade.Calls(today.Number)), new(UiActions.ClosePage, "Cancel")],
            Cards = cards,
        };
    }

    /// <summary>The dawn of <paramref name="today"/>: the day's prices, and the keys that put them away.</summary>
    public PageText Dawn(StationDay today)
    {
        var hints = new[] { Hint(UiActions.EndDay, "start the day"), Hint(UiActions.OpenTender, "the Tender's call") };
        var dawn = DawnReadout.Of(Board(today), trade);
        return PageText.Plain($"{dawn}\n\n{string.Join("   ", hints)}") with
        {
            Actions = [new(UiActions.EndDay, "Continue"), new(UiActions.OpenTender, "Tender"),
                new(UiActions.PriceBoard, "Close")],
        };
    }

    /// <summary>The dawn of <paramref name="today"/>, with the news of <paramref name="night"/> on top.</summary>
    public PageText Dawn(StationDay today, Overnight night)
    {
        var news = DawnNews.Of(night, today.Stored, catalogue.Use(today));
        return Dawn(today) with { Notice = Joined(news, _contracts.Lapsed(today)) };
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

    private static string Joined(params string[] texts) => string.Join('\n', texts.Where(text => text.Length > 0));
    private PageCard NeedCard(SupplyKind kind, StationDay today)
    {
        var need = SupplyNeed.Of(kind);
        var held = need.InStore(today.Stored);
        var use = need.DailyUse(catalogue.Use(today));
        var amount = use > 0
            ? $"{need.Amount(held)} in store\n{Wording.Invariant($"{held / use:0.#} days")} at {need.Amount(use)} per day"
            : $"{need.Amount(held)} in store" +
                (kind == SupplyKind.Medical ? "\nUsed after an injury" : string.Empty);
        return new PageCard(need.Label, amount);
    }

    private string Hint(StringName action, string what) => string.Concat(Keys(action), ": ", what);

    private string Keys(StringName action) =>
        InputBindings.Describe(controls.Actions.First(binding => binding.Action == action.ToString()));
}
