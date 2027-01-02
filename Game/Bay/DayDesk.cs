using WriteOff.Core.Sorting;
using WriteOff.Core.Trade;
using WriteOff.Game.Hud;

namespace WriteOff.Game.Bay;

/// <summary>The day page over the screen and how the end-day key closes it or sleeps.</summary>
public sealed class DayDesk(StationStores stores, PageScreen screen, DayPages pages)
{
    private readonly DaySleepDesk _night = new(stores, screen, pages);
    private readonly TenderQuoteDesk _quote = new(stores, screen, pages);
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

        if (Page == DayPage.Night)
        {
            Sleep(8);
            return;
        }

        Close();
    }

    public void Sleep(int hours) => _night.Sleep(Page, hours, Close);

    public void Cook() => _night.Cook(Page);

    /// <summary>Puts the dawn's page up with the news of <paramref name="night"/>.</summary>
    public void Wake(Overnight night)
    {
        Page = DayPage.Dawn;
        screen.Open(_night.Dawn(night));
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
        _quote.Clear();
        if (page == DayPage.Tender)
        {
            _quote.Show(Cursors.SelectedHazmatBuyer);
            return;
        }

        screen.Open(DayPageContent.Of(page, new DayPageContext(stores, this, pages)));
    }

    /// <summary>Moves the cursor of the supply screen or of the catalogue, whichever is up.</summary>
    public void Move(CursorStep step)
    {
        var stock = stores.Today.Stock.Plus(ReportStock.Of(stores.Bay.Drops.Reports));
        if (Cursors.MoveHazmatBuyer(Page, step, stock) ||
            Cursors.Move(Page, step, pages.Board(stores.Today)))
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
        if (Page == DayPage.Tender)
        {
            _quote.Show(Cursors.SelectedHazmatBuyer, news);
            return;
        }

        screen.Open(DayPageContent.WithNotice(Page, new DayPageContext(stores, this, pages), news));
    }

    internal TenderQuote? ConfirmSale() => _quote.Confirm(Cursors.SelectedHazmatBuyer);

    /// <summary>Puts the page away.</summary>
    public void Close()
    {
        Page = DayPage.None;
        _quote.Clear();
        screen.Close();
    }
}
