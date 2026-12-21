using System.Collections.Generic;
using Godot;
using WriteOff.Core.Controls;
using WriteOff.Core.Survival;
using WriteOff.Core.Trade;
using WriteOff.Game.Common;
using WriteOff.Game.Hud;
using WriteOff.Game.Ring;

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
    private TenderCounter _counter = null!;

    [Export]
    public StationStores Stores { get; set; } = null!;

    [Export]
    public PageScreen Page { get; set; } = null!;

    [Export]
    public HudLayer Hud { get; set; } = null!;

    /// <summary>The dump tug, which visits before the dawn's page is written, so the page can tell of it.</summary>
    [Export]
    public TugRun Tug { get; set; } = null!;

    public override void _Ready()
    {
        _trade = DataFiles.Load<TradeTunables>("trade.json");
        var pages = new DayPages(
            _trade,
            DataFiles.Load<SurvivalTunables>("survival.json"),
            DataFiles.Load<ControlBindings>("controls.json"));
        _desk = new DayDesk(Stores, Page, pages);
        _tender = new TenderDesk(Stores, new Tender(_trade), pages);
        _counter = new TenderCounter(_tender, _desk, notice => Hud.ShowRescue(notice, _trade.NoticeSeconds));
        _keys[UiActions.SwitchDiet] = () => Stores.Track(Stores.Today.WithOtherDiet());
        _keys[UiActions.EndDay] = _desk.EndDay;
        _keys[UiActions.PriceBoard] = () => _desk.Toggle(DayPage.Dawn);
        _keys[UiActions.OpenTender] = _counter.Open;
        _keys[UiActions.TenderSell] = () => _counter.Deal(_tender.Sell);
        _keys[UiActions.BoardShuttle] = _desk.Close;
        foreach (var (action, kind) in TenderDesk.Packs)
        {
            _keys[action] = () => _counter.Deal(() => _tender.Buy(kind));
        }

        Stores.Woke += waking => _desk.Wake(new Overnight(waking, Tug.Visit()));
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        // The keys of the day work only while the player is out of the shuttle, where the supplies panel shows. A
        // rescue in flight still puts the dawn's page over the cockpit, so the key the page names puts it away there.
        if (!Hud.Supplies.IsVisibleInTree())
        {
            if (@event.IsActionPressed(UiActions.EndDay))
            {
                _desk.Close();
            }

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
}
