namespace WriteOff.Game.Bay;

/// <summary>The keys of the Tender's call: opening its counter and striking a deal across it.</summary>
public sealed class TenderCounter(TenderDesk tender, DayDesk desk, System.Action<string> say)
{
    // A day the Tender does not call says so, and gives the next call, instead of opening an empty counter.
    public void Open()
    {
        if (desk.Page != DayPage.Tender && !tender.Calls)
        {
            say(tender.Away());
            return;
        }

        desk.Toggle(DayPage.Tender);
    }

    // A deal is struck only across the open counter, and the counter is written again from what the deal left.
    public void Deal(System.Func<string> deal)
    {
        if (desk.Page != DayPage.Tender)
        {
            return;
        }

        say(deal());
        desk.Show(DayPage.Tender);
    }
}
