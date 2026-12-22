using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Controls;
using WriteOff.Core.Sorting;
using WriteOff.Core.Survival;
using WriteOff.Core.Trade;
using WriteOff.Game.Common;
using WriteOff.Game.Hud;

namespace WriteOff.Game.Bay;

/// <summary>
/// The pages of the day: the night screen, the dawn's price board, the Tender's call and its supply screen, with the
/// keys each answers to.
/// </summary>
public sealed class DayPages(TradeTunables trade, SurvivalTunables survival, ControlBindings controls)
{
    private readonly PriceRelay _relay = new(trade);
    private readonly ContractBook _contracts = new(trade);
    private readonly Runway _runway = new(survival);
    private readonly SupplyScreen _supplies = new(survival);

    /// <summary>The price board of <paramref name="today"/>, with the prices its buyers have been flooded to.</summary>
    public PriceBoard Board(StationDay today) => _relay.Board(today.Number, today.Sales);

    /// <summary>
    /// The night screen of <paramref name="today"/>: the runway as its one headline number, and the small lines of the
    /// day below it.
    /// </summary>
    public PageText Night(StationDay today)
    {
        var runway = _runway.Days(today, Board(today));
        var hints = new[] { Hint(UiActions.EndDay, "sleep until dawn"), Hint(UiActions.PriceBoard, "today's prices") };
        var night = NightReadout.Of(today, trade);
        return new PageText(NightReadout.Headline(runway), $"{night}\n\n{string.Join("   ", hints)}");
    }

    /// <summary>The dawn of <paramref name="today"/>: the day's prices, and the keys that put them away.</summary>
    public PageText Dawn(StationDay today)
    {
        var hints = new[] { Hint(UiActions.EndDay, "start the day"), Hint(UiActions.OpenTender, "the Tender's call") };
        var dawn = DawnReadout.Of(Board(today), trade);
        return PageText.Plain($"{dawn}\n\n{string.Join("   ", hints)}");
    }

    /// <summary>The dawn of <paramref name="today"/>, with the news of <paramref name="night"/> on top.</summary>
    public PageText Dawn(StationDay today, Overnight night) =>
        Dawn(today) with { Notice = Joined(DawnNews.Of(night, today.Stored, survival), _contracts.Lapsed(today)) };

    /// <summary>
    /// The Tender's call on <paramref name="today"/>, with <paramref name="inBay"/> and the store up for sale.
    /// </summary>
    public PageText Tender(StationDay today, IEnumerable<StockLot> inBay)
    {
        var text = TenderReadout.Of(today, today.Stock.Plus(inBay), Board(today));
        var sell = Hint(UiActions.TenderSell, "sell it all");
        var supplies = Hint(UiActions.OpenSupplies, "the supply screen");
        return PageText.Plain($"{Joined(text, _contracts.Lines(today))}\n\n{sell}   {supplies}");
    }

    /// <summary>The supply screen of <paramref name="today"/>, with <paramref name="cursor"/> on an option.</summary>
    public PageText Supplies(StationDay today, SupplyCursor cursor)
    {
        var text = _supplies.Of(today, Board(today), cursor);
        var need = $"{Keys(UiActions.SupplyUp)}, {Keys(UiActions.SupplyDown)}: need";
        var option = $"{Keys(UiActions.SupplyLeft)}, {Keys(UiActions.SupplyRight)}: option";
        var hints = new[]
        {
            need, option, Hint(UiActions.BuySupply, "buy it"), Hint(UiActions.OpenSupplies, "done"),
        };
        return PageText.Plain($"{text}\n\n{string.Join("   ", hints)}");
    }

    private static string Joined(params string[] texts) => string.Join('\n', texts.Where(text => text.Length > 0));

    private string Hint(StringName action, string what) => string.Concat(Keys(action), ": ", what);

    private string Keys(StringName action) =>
        InputBindings.Describe(controls.Actions.First(binding => binding.Action == action.ToString()));
}
