using System.Linq;
using WriteOff.Core.Station;
using WriteOff.Core.Survival;
using WriteOff.Core.Trade;
using WriteOff.Game.Hud;

namespace WriteOff.Game.Bay;

internal sealed class HabReadoutCards(Catalogue catalogue)
{
    public System.Collections.Generic.IReadOnlyList<PageCard> Of(StationDay today, PriceBoard board)
    {
        var cards = board.Needs.Select(kind => Need(kind, today)).ToList();
        cards.Insert(0, new PageCard("Hab", $"Day {today.Number} | {today.Credits:#,0} cr"));
        cards.Add(new PageCard("Sorted stock", $"{today.Stock.Lots.Sum(lot => lot.Kilograms):#,0.#} kg ready to sell"));
        return cards;
    }

    private PageCard Need(SupplyKind kind, StationDay today)
    {
        var need = SupplyNeed.Of(kind);
        var held = need.InStore(today.Stored);
        var use = need.DailyUse(catalogue.Use(today));
        var days = use > 0 ? $"\n{held / use:0.#} days left" : string.Empty;
        var heading = kind switch
        {
            SupplyKind.Oxygen => "Air / oxygen",
            SupplyKind.Food => "Food and meals",
            _ => need.Label,
        };
        var meal = kind == SupplyKind.Food ? $"\nNext meal: {today.Stored.NextMeal}" : string.Empty;
        return new PageCard(heading, $"{need.Amount(held)} in stock{days}{meal}");
    }
}
