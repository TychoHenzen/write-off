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

    /// <summary>The option the supply screen has marked.</summary>
    public SupplyCursor Cursor { get; private set; }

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
    public void Toggle(DayPage page)
    {
        if (Page == page)
        {
            Close();
            return;
        }

        Show(page);
    }

    /// <summary>Puts <paramref name="page"/> up, written from the day and the bay as they are now.</summary>
    public void Show(DayPage page)
    {
        Page = page;
        var today = stores.Today;
        screen.Open(page switch
        {
            DayPage.Night => pages.Night(today),
            DayPage.Dawn => pages.Dawn(today),
            DayPage.Supplies => pages.Supplies(today, Cursor),
            _ => pages.Tender(today, ReportStock.Of(stores.Bay.Drops.Reports)),
        });
    }

    /// <summary>Moves the supply screen's cursor, while that screen is up.</summary>
    public void Move(CursorStep step)
    {
        if (Page != DayPage.Supplies)
        {
            return;
        }

        Cursor = Cursor.Moved(step, pages.Board(stores.Today.Number));
        Show(DayPage.Supplies);
    }

    /// <summary>
    /// Writes the supply screen again with <paramref name="news"/> of a purchase on it, because the page covers the
    /// HUD's notice.
    /// </summary>
    public void Report(string news) => screen.Open(pages.Supplies(stores.Today, Cursor) with { Notice = news });

    /// <summary>Puts the page away.</summary>
    public void Close()
    {
        Page = DayPage.None;
        screen.Close();
    }
}
