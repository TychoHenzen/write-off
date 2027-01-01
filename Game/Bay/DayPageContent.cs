using WriteOff.Core.Sorting;
using WriteOff.Game.Hud;

namespace WriteOff.Game.Bay;

internal static class DayPageContent
{
    public static PageText Of(DayPage page, DayPageContext context)
    {
        var today = context.Stores.Today;
        var inBay = ReportStock.Of(context.Stores.Bay.Drops.Reports);
        return page switch
        {
            DayPage.Night => context.Pages.Night(today),
            DayPage.Dawn => context.Pages.Dawn(today),
            DayPage.Prices => context.Pages.Prices(today),
            DayPage.Supplies => context.Pages.Supplies(today, context.Desk.Cursors.Supplies),
            DayPage.Catalogue => context.Pages.Catalogue(today, context.Desk.Cursors.Module),
            DayPage.Finds => FindsPage.Of(context.Stores.Bay.Board, today.Stock.Plus(inBay)),
            _ => context.Pages.Tender(today, inBay, context.Desk.Cursors.SelectedHazmatBuyer),
        };
    }

    public static PageText WithNotice(DayPage page, DayPageContext context, string notice)
    {
        var today = context.Stores.Today;
        var content = page switch
        {
            DayPage.Catalogue => context.Pages.Catalogue(today, context.Desk.Cursors.Module),
            DayPage.Tender => context.Pages.Tender(
                today,
                ReportStock.Of(context.Stores.Bay.Drops.Reports),
                context.Desk.Cursors.SelectedHazmatBuyer),
            _ => context.Pages.Supplies(today, context.Desk.Cursors.Supplies),
        };
        return content with { Notice = notice };
    }
}
