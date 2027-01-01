using System.Collections.Generic;
using System.Linq;
using Godot;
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
    private readonly PriceRelay _relay = new(trade);
    private readonly ContractBook _contracts = new(trade);
    private readonly StationPower _power = new(DataFiles.Load<PowerTunables>("power.json"));

    /// <summary>The price board of <paramref name="today"/>, with the prices its buyers have been flooded to.</summary>
    public PriceBoard Board(StationDay today) => _relay.Board(today.Number, today.Sales);

    /// <summary>
    /// The night screen of <paramref name="today"/>: the runway as its one headline number, and the small lines of the
    /// day below it.
    /// </summary>
    public PageText Night(StationDay today)
    {
        var runway = new Runway(catalogue.Use(today)).Days(today, Board(today));
        var hints = new[] { Hint(UiActions.EndDay, "sleep until dawn"), Hint(UiActions.PriceBoard, "today's prices") };
        var night = $"{_power.Line(today.BatteryBanks)}\n{NightReadout.Of(today, trade)}";
        return new PageText(NightReadout.Headline(runway), $"{night}\n\n{string.Join("   ", hints)}")
        {
            Actions = [new(UiActions.EndDay, "Sleep until dawn"), new(UiActions.PriceBoard, "Price board"),
                new(UiActions.OpenSupplies, "Supplies"), new(UiActions.ClosePage, "Cancel")],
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
    public PageText Tender(StationDay today, IEnumerable<StockLot> inBay, HazmatBuyer buyer)
    {
        var stock = today.Stock.Plus(inBay);
        var hasHazmat = stock.Lots.Any(lot => lot.Channel == HazmatTerms.Channel);
        var text = TenderReadout.Of(today, trade.Hazmat.ForBuyer(stock, buyer), Board(today));
        var sell = Hint(UiActions.TenderSell, "sell it all");
        var supplies = Hint(UiActions.OpenSupplies, "the supply screen");
        var modules = Hint(UiActions.OpenCatalogue, "the catalogue");
        var selector = hasHazmat ? $"   {Keys(UiActions.SupplyLeft)}/{Keys(UiActions.SupplyRight)}: hazmat buyer" : "";
        var selected = hasHazmat ? $" (hazmat buyer: {HazmatTerms.BuyerName(buyer)})" : "";
        return PageText.Plain(
            $"{Joined(text + selected, _contracts.Lines(today))}\n\n{sell}   {supplies}   {modules}{selector}") with
        {
            Actions = [new(UiActions.TenderSell, "Sell stock", hasHazmat || !stock.IsEmpty),
                new(UiActions.OpenSupplies, "Supplies"), new(UiActions.OpenCatalogue, "Modules"),
                .. BuyerActions(hasHazmat),
                new(UiActions.ClosePage, "Close")],
        };
    }

    /// <summary>The supply screen of <paramref name="today"/>, with <paramref name="cursor"/> on an option.</summary>
    public PageText Supplies(StationDay today, SupplyCursor cursor)
    {
        var text = new SupplyScreen(catalogue.Use(today)).Of(today, Board(today), cursor);
        var need = $"{Keys(UiActions.SupplyUp)}, {Keys(UiActions.SupplyDown)}: need";
        var option = $"{Keys(UiActions.SupplyLeft)}, {Keys(UiActions.SupplyRight)}: option";
        var hints = new[]
        {
            need, option, Hint(UiActions.BuySupply, "buy it"), Hint(UiActions.OpenSupplies, "done"),
        };
        return PageText.Plain($"{text}\n\n{string.Join("   ", hints)}") with
        {
            Actions = [new(UiActions.SupplyUp, "Previous need"), new(UiActions.SupplyDown, "Next need"),
                new(UiActions.SupplyLeft, "Previous option"), new(UiActions.SupplyRight, "Next option"),
                new(UiActions.BuySupply, "Buy selected"), new(UiActions.ClosePage, "Cancel")],
        };
    }

    /// <summary>The catalogue on <paramref name="today"/>, with <paramref name="cursor"/> on a module.</summary>
    public PageText Catalogue(StationDay today, int cursor)
    {
        var text = catalogue.Of(today, Board(today), cursor);
        var move = $"{Keys(UiActions.SupplyUp)}, {Keys(UiActions.SupplyDown)}: module";
        var hints = new[] { move, Hint(UiActions.BuySupply, "build it"), Hint(UiActions.OpenCatalogue, "done") };
        return PageText.Plain($"{text}\n\n{string.Join("   ", hints)}") with
        {
            Actions = [new(UiActions.SupplyUp, "Previous module"), new(UiActions.SupplyDown, "Next module"),
                new(UiActions.BuySupply, "Build selected"), new(UiActions.ClosePage, "Cancel")],
        };
    }

    private static string Joined(params string[] texts) => string.Join('\n', texts.Where(text => text.Length > 0));

    private static PageAction[] BuyerActions(bool hasHazmat) => hasHazmat
        ? [new(UiActions.SupplyLeft, "Previous buyer"), new(UiActions.SupplyRight, "Next buyer")]
        : [];

    private string Hint(StringName action, string what) => string.Concat(Keys(action), ": ", what);

    private string Keys(StringName action) =>
        InputBindings.Describe(controls.Actions.First(binding => binding.Action == action.ToString()));
}
