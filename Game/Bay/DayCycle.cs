using System.Collections.Generic;
using Godot;
using WriteOff.Core.Controls;
using WriteOff.Core.Survival;
using WriteOff.Core.Trade;
using WriteOff.Game.Common;
using WriteOff.Game.Hud;

namespace WriteOff.Game.Bay;

/// <summary>
/// The day from dawn to night. The end-day key opens the night screen, with the days of runway as its headline, and
/// the key again sleeps until dawn, which shows the new day's price board. On the days the Tender calls its call opens
/// on a key: the sorted stock is sold to each channel's one buyer, and packs of supplies are bought with the credits.
/// </summary>
public partial class DayCycle : Node
{
    private readonly Dictionary<StringName, System.Action> _keys = [];
    private TradeTunables _trade = null!;
    private DayDesk _desk = null!;
    private TenderDesk _tender = null!;

    [Export]
    public StationStores Stores { get; set; } = null!;

    [Export]
    public PageScreen Page { get; set; } = null!;

    [Export]
    public HudLayer Hud { get; set; } = null!;

    public override void _Ready()
    {
        _trade = DataFiles.Load<TradeTunables>("trade.json");
        var pages = new DayPages(
            _trade,
            DataFiles.Load<SurvivalTunables>("survival.json"),
            DataFiles.Load<ControlBindings>("controls.json"));
        _desk = new DayDesk(Stores, Page, pages);
        _tender = new TenderDesk(Stores, new Tender(_trade), pages);
        _keys[UiActions.SwitchDiet] = () => Stores.Track(Stores.Today.WithOtherDiet());
        _keys[UiActions.EndDay] = _desk.EndDay;
        _keys[UiActions.PriceBoard] = () => _desk.Toggle(DayPage.Dawn);
        _keys[UiActions.OpenTender] = OpenTender;
        _keys[UiActions.TenderSell] = () => Trade(_tender.Sell);
        _keys[UiActions.BoardShuttle] = _desk.Close;
        foreach (var (action, kind) in TenderDesk.Packs)
        {
            _keys[action] = () => Trade(() => _tender.Buy(kind));
        }

        Stores.Woke += () => _desk.Show(DayPage.Dawn);
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        // The keys of the day work only while the player is out of the shuttle, where the supplies panel shows.
        if (!Hud.Supplies.IsVisibleInTree())
        {
            return;
        }

        foreach (var key in _keys)
        {
            if (@event.IsActionPressed(key.Key))
            {
                key.Value();
            }
        }
    }

    // A day the Tender does not call says so, and gives the next call, instead of opening an empty counter.
    private void OpenTender()
    {
        if (_desk.Page != DayPage.Tender && !_tender.Calls)
        {
            Say(_tender.Away());
            return;
        }

        _desk.Toggle(DayPage.Tender);
    }

    // A deal is struck only across the open counter, and the counter is written again from what the deal left.
    private void Trade(System.Func<string> deal)
    {
        if (_desk.Page != DayPage.Tender)
        {
            return;
        }

        Say(deal());
        _desk.Show(DayPage.Tender);
    }

    private void Say(string notice) => Hud.ShowRescue(notice, _trade.NoticeSeconds);
}
