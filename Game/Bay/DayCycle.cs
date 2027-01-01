using System.Collections.Generic;
using Godot;
using WriteOff.Core.Controls;
using WriteOff.Core.Shuttle;
using WriteOff.Core.Trade;
using WriteOff.Game.Common;
using WriteOff.Game.Hud;
using WriteOff.Game.Ring;
using WriteOff.Game.Shuttle;

namespace WriteOff.Game.Bay;

/// <summary>
/// The day from dawn to night. The end-day key opens the night screen, with the days of runway as its headline, and
/// the key again sleeps until dawn, which shows the new day's price board. On the days the Tender calls its call opens
/// on a key: the sorted stock is sold to each channel's one buyer, and on its supply screen packs for each need are
/// bought with the credits.
/// </summary>
public partial class DayCycle : Node
{
    private readonly Dictionary<StringName, System.Action> _keys = [];
    private TradeTunables _trade = null!;
    private DayDesk _desk = null!;

    [Export]
    public StationStores Stores { get; set; } = null!;

    [Export]
    public PageScreen Page { get; set; } = null!;

    [Export]
    public HudLayer Hud { get; set; } = null!;

    [Export]
    public ShuttleHangar Hangar { get; set; } = null!;

    /// <summary>The dump tug, which visits before the dawn's page is written, so the page can tell of it.</summary>
    [Export]
    public TugRun Tug { get; set; } = null!;

    public override void _Ready()
    {
        _trade = DataFiles.Load<TradeTunables>("trade.json");
        var pages = new DayPages(
            _trade,
            Stores.Catalogue,
            DataFiles.Load<ControlBindings>("controls.json"));
        _desk = new DayDesk(Stores, Page, pages);
        var tender = new TenderDesk(Stores, new Tender(_trade), pages);
        var counter = new TenderCounter(tender, _desk, notice => Hud.ShowRescue(notice, _trade.NoticeSeconds));
        counter.Bind(_keys);
        _keys[UiActions.EndDay] = _desk.EndDay;
        _keys[UiActions.PriceBoard] = () => _desk.Toggle(DayPage.Dawn);
        _keys[UiActions.BoardShuttle] = _desk.Close;
        Page.ActionPressed += action =>
        {
            if (action == UiActions.ClosePage)
            {
                _desk.Close();
                return;
            }

            if (_keys.TryGetValue(action, out var execute))
            {
                execute();
            }
        };

        Stores.Woke += waking => _desk.Wake(new Overnight(waking, Tug.Visit()));
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (Page.IsOpen && @event is InputEventKey { Pressed: true, Keycode: Key.Escape })
        {
            _desk.Close();
            GetViewport().SetInputAsHandled();
            return;
        }

        // A rescue page stays closable from the cockpit, while station actions require the player to be outside.
        if (Hangar.State != ShuttleState.Parked)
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
