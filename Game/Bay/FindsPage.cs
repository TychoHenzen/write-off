using System.Linq;
using WriteOff.Core.Sorting;
using WriteOff.Core.Story;
using WriteOff.Game.Common;
using WriteOff.Game.Hud;

namespace WriteOff.Game.Bay;

internal static class FindsPage
{
    public static PageText Of(EvidenceBoard evidence, Stockroom stock)
    {
        var finds = evidence.Pins.Select(pin => new PageCard(pin.Ship.Name, pin.Words)).ToList();
        finds.AddRange(stock.Lots.Select(StockCard));
        if (finds.Count == 0)
        {
            finds.Add(new PageCard("No finds yet", "Read a wreck's records or inspect its evidence during the day."));
        }

        return new PageText("Today's finds", string.Empty)
        {
            Cards = finds,
            Actions = [new(UiActions.ClosePage, "Close")],
        };
    }

    private static PageCard StockCard(StockLot lot)
    {
        var grade = lot.Grade is { } value ? $", grade {value}" : string.Empty;
        return new PageCard(lot.Channel.Replace('_', ' '), $"{lot.Kilograms:#,0.#} kg{grade}");
    }
}
