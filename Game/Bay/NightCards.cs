using System.Collections.Generic;
using System.Linq;
using WriteOff.Core.Power;
using WriteOff.Core.Readouts;
using WriteOff.Core.Station;
using WriteOff.Core.Survival;
using WriteOff.Core.Trade;
using WriteOff.Game.Hud;

namespace WriteOff.Game.Bay;

/// <summary>Station stores, use and day details shown on the night page.</summary>
internal sealed class NightCards(Catalogue catalogue, StationPower power, TradeTunables trade)
{
    public IReadOnlyList<PageCard> Of(StationDay today, PriceBoard board)
    {
        var cards = board.Needs.Select(kind => Need(kind, today, catalogue)).ToList();
        var station = NightReadout.Of(today, trade).Split('\n').Skip(1);
        cards.Insert(0, new PageCard("Station", string.Join('\n', station)));
        var powerAt = cards.FindIndex(card => card.Heading == "Power");
        cards[powerAt] = cards[powerAt] with
        {
            Details = $"{cards[powerAt].Details}\n{power.Line(today.BatteryBanks)}",
        };
        return cards;
    }

    private static PageCard Need(SupplyKind kind, StationDay today, Catalogue catalogue)
    {
        var need = SupplyNeed.Of(kind);
        var held = need.InStore(today.Stored);
        var use = need.DailyUse(catalogue.Use(today));
        var days = use > 0 ? Wording.Invariant($"{held / use:0.#} days") : string.Empty;
        var details = use > 0
            ? $"{need.Amount(held)} in store\n{days} at {need.Amount(use)} per day"
            : $"{need.Amount(held)} in store" +
                (kind == SupplyKind.Medical ? "\nUsed after an injury" : string.Empty);
        return new PageCard(need.Label, details);
    }
}
