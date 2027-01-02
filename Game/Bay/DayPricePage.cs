using System.Linq;
using WriteOff.Core.Survival;
using WriteOff.Core.Trade;
using WriteOff.Game.Common;
using WriteOff.Game.Hud;

namespace WriteOff.Game.Bay;

internal static class DayPricePage
{
    public static PageText Of(StationDay today, PriceBoard board, TradeTunables trade)
    {
        var lines = board.Text.Split('\n').Where(line => line.Length > 0)
            .Select(Row).OfType<PageCard>().ToArray();
        return new PageText($"Buyers' price board, day {board.Day}",
            $"{DawnReadout.Of(board, trade)}\n\nCredits: {today.Credits:#,0} cr") with
        {
            Actions = [new(UiActions.PriceBoard, "Back to hab"), new(UiActions.ClosePage, "Close")],
            Cards = [new PageCard("Credits", $"{today.Credits:#,0} cr"), .. lines],
        };
    }

    private static PageCard? Row(string line)
    {
        var divider = line.IndexOf(':');
        return divider < 0 ? null : new PageCard(line[..divider], line[(divider + 1)..].Trim());
    }
}
