using WriteOff.Core.Sorting;
using WriteOff.Game.Hud;

namespace WriteOff.Game.Bay;

internal static class DayPageContent
{
    public static PageText Of(DayPage page, StationStores stores, DayDesk desk, DayPages pages)
    {
        var today = stores.Today;
        var inBay = ReportStock.Of(stores.Bay.Drops.Reports);
        return page switch
        {
            DayPage.Night => pages.Night(today),
            DayPage.Dawn => pages.Dawn(today),
            DayPage.Prices => pages.Prices(today),
            DayPage.Supplies => pages.Supplies(today, desk.Cursors.Supplies),
            DayPage.Catalogue => pages.Catalogue(today, desk.Cursors.Module),
            DayPage.Finds => FindsPage.Of(stores.Bay.Board, today.Stock.Plus(inBay)),
            _ => pages.Tender(today, inBay, desk.Cursors.SelectedHazmatBuyer),
        };
    }

    public static PageText WithNotice(DayPage page, StationStores stores, DayDesk desk, DayPages pages, string notice)
    {
        var today = stores.Today;
        var content = page switch
        {
            DayPage.Catalogue => pages.Catalogue(today, desk.Cursors.Module),
            DayPage.Tender => pages.Tender(today, ReportStock.Of(stores.Bay.Drops.Reports), desk.Cursors.SelectedHazmatBuyer),
            _ => pages.Supplies(today, desk.Cursors.Supplies),
        };
        return content with { Notice = notice };
    }
}
