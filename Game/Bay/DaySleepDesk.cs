using System;
using WriteOff.Core.Survival;
using WriteOff.Core.Trade;
using WriteOff.Game.Common;
using WriteOff.Game.Hud;

namespace WriteOff.Game.Bay;

internal sealed class DaySleepDesk(StationStores stores, PageScreen screen, DayPages pages)
{
    private StationDay? _beforeSleep;
    private int _hours;

    public void Sleep(DayPage page, int hours, Action close)
    {
        if (page != DayPage.Night)
        {
            return;
        }

        _beforeSleep = stores.Today;
        _hours = hours;
        close();
        var tiredSeconds = hours < 8 ? DataFiles.Load<TirednessTunables>("tiredness.json").MildAfterSeconds + 1 : 0;
        stores.Sleep(tiredSeconds);
    }

    public void Cook(DayPage page)
    {
        if (page == DayPage.Night)
        {
            screen.Open(pages.Night(stores.Today) with { Notice = pages.Cook(stores.Today) });
        }
    }

    public PageText Dawn(Overnight night)
    {
        var summary = _beforeSleep is { } before ? DawnSummary.Of(before, stores.Today, _hours) : string.Empty;
        _beforeSleep = null;
        return pages.Dawn(stores.Today, night, summary);
    }
}
