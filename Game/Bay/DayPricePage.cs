using WriteOff.Core.Survival;
using WriteOff.Core.Trade;
using WriteOff.Game.Common;
using WriteOff.Game.Hud;

namespace WriteOff.Game.Bay;

internal static class DayPricePage
{
    public static PageText Of(StationDay today, PriceBoard board, TradeTunables trade) =>
        PageText.Plain($"{DawnReadout.Of(board, trade)}\n\nCredits: {today.Credits:#,0} cr") with
        {
            Actions = [new(UiActions.PriceBoard, "Back to hab"), new(UiActions.ClosePage, "Close")],
        };
}
