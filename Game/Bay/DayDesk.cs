using System.Linq;
using WriteOff.Core.Sorting;
using WriteOff.Core.Trade;
using WriteOff.Game.Hud;

namespace WriteOff.Game.Bay;

/// <summary>
/// The page of the day that is up over the screen, and what the end-day key does to it: the first press opens the
/// night screen, the second sleeps until dawn, and a press on any other page puts it away.
/// </summary>
public sealed class DayDesk(StationStores stores, PageScreen screen, DayPages pages)
{
    /// <summary>The page up now.</summary>
    public DayPage Page { get; private set; }

    /// <summary>Where the supply screen and the catalogue have their cursors.</summary>
    public DayCursors Cursors { get; } = new(stores.Catalogue);

    /// <summary>Day to night screen, night screen to sleep, and any other page to the day.</summary>
    public void EndDay()
    {
        if (Page == DayPage.None)
        {
            Show(DayPage.Night);
            return;
        }

        var asleep = Page == DayPage.Night;
        Close();
        if (asleep)
        {
            stores.Sleep();
        }
    }

    /// <summary>Puts the dawn's page up with the news of <paramref name="night"/>.</summary>
    public void Wake(Overnight night)
    {
        Page = DayPage.Dawn;
        screen.Open(pages.Dawn(stores.Today, night));
    }

    /// <summary>Puts <paramref name="page"/> up, or away when it is up already.</summary>
    public void Toggle(DayPage page, HazmatBuyer hazmatBuyer = HazmatBuyer.LicensedHandler)
    {
        if (Page == page)
        {
            Close();
            return;
        }

        Show(page, hazmatBuyer);
    }

    /// <summary>Puts <paramref name="page"/> up, written from the day and the bay as they are now.</summary>
    public void Show(DayPage page, HazmatBuyer hazmatBuyer = HazmatBuyer.LicensedHandler)
    {
        Page = page;
        var today = stores.Today;
        screen.Open(page switch
        {
            DayPage.Night => pages.Night(today),
            DayPage.Dawn => pages.Dawn(today),
            DayPage.Supplies => pages.Supplies(today, Cursors.Supplies),
            DayPage.Catalogue => pages.Catalogue(today, Cursors.Module),
            _ => pages.Tender(today, today.Stock.Lots.Concat(
                ReportStock.Of(stores.Bay.Drops.Reports, hazmatBuyer)), hazmatBuyer),
        });
    }

    /// <summary>Moves the cursor of the supply screen or of the catalogue, whichever is up.</summary>
    public void Move(CursorStep step)
    {
        if (Cursors.Move(Page, step, pages.Board(stores.Today)))
        {
            Show(Page);
        }
    }

    /// <summary>
    /// Writes the page that is up again with <paramref name="news"/> of a purchase on it, because the page covers the
    /// HUD's notice.
    /// </summary>
    public void Report(string news)
    {
        var today = stores.Today;
        var page = Page == DayPage.Catalogue
            ? pages.Catalogue(today, Cursors.Module)
            : pages.Supplies(today, Cursors.Supplies);
        screen.Open(page with { Notice = news });
    }

    /// <summary>Puts the page away.</summary>
    public void Close()
    {
        Page = DayPage.None;
        screen.Close();
    }
}
