using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Controls;
using WriteOff.Core.Power;
using WriteOff.Core.Sorting;
using WriteOff.Core.Survival;
using WriteOff.Core.Trade;
using WriteOff.Game.Common;
using WriteOff.Game.Hud;
namespace WriteOff.Game.Bay;
/// <summary>
/// The pages of the day: the night screen, the dawn's price board and the Tender's call, with the keys each answers to.
/// </summary>
public sealed class DayPages(TradeTunables trade, SurvivalTunables survival, ControlBindings controls)
{
    private static readonly StringName[] BuyKeys =
        [UiActions.BuyFood, UiActions.BuyWater, UiActions.BuyOxygen, UiActions.BuyFuel];

    private readonly PriceRelay _relay = new(trade);
    private readonly Runway _runway = new(survival);
    private readonly StationPower _power = new(DataFiles.Load<PowerTunables>("power.json"));

    /// <summary>The price board of <paramref name="day"/>.</summary>
    public PriceBoard Board(int day) => _relay.Board(day);

    /// <summary>
    /// The night screen of <paramref name="today"/>: the runway as its one headline number, and the small lines of the
    /// day below it.
    /// </summary>
    public PageText Night(StationDay today)
    {
        var runway = _runway.Days(today, _relay.Board(today.Number));
        var hints = new[] { Hint(UiActions.EndDay, "sleep until dawn"), Hint(UiActions.PriceBoard, "today's prices") };
        var night = $"{_power.Line(today.BatteryBanks)}\n{NightReadout.Of(today, trade)}";
        return new PageText(NightReadout.Headline(runway), $"{night}\n\n{string.Join("   ", hints)}");
    }

    /// <summary>The dawn of <paramref name="today"/>: the day's prices, and the keys that put them away.</summary>
    public PageText Dawn(StationDay today)
    {
        var hints = new[] { Hint(UiActions.EndDay, "start the day"), Hint(UiActions.OpenTender, "the Tender's call") };
        var dawn = DawnReadout.Of(_relay.Board(today.Number), trade);
        return PageText.Plain($"{dawn}\n\n{string.Join("   ", hints)}");
    }

    /// <summary>The dawn of <paramref name="today"/>, with the news of <paramref name="night"/> on top.</summary>
    public PageText Dawn(StationDay today, Overnight night) =>
        Dawn(today) with { Notice = DawnNews.Of(night, today.Stored, survival) };

    /// <summary>
    /// The Tender's call on <paramref name="today"/>, with <paramref name="inBay"/> and the store up for sale.
    /// </summary>
    public PageText Tender(StationDay today, IEnumerable<StockLot> inBay)
    {
        var text = TenderReadout.Of(today, today.Stock.Plus(inBay), _relay.Board(today.Number));
        var buys = string.Join(" / ", BuyKeys.Select(Keys));
        var sell = Hint(UiActions.TenderSell, "sell it all");
        return PageText.Plain($"{text}\n\n{sell}   {buys}: buy food, water, oxygen, fuel");
    }

    private string Hint(StringName action, string what) => string.Concat(Keys(action), ": ", what);

    private string Keys(StringName action) =>
        InputBindings.Describe(controls.Actions.First(binding => binding.Action == action.ToString()));
}
