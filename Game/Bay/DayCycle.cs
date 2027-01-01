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
        _keys[UiActions.FullSleep] = () => _desk.Sleep(8);
        _keys[UiActions.ShortSleep] = () => _desk.Sleep(4);
        _keys[UiActions.Cook] = _desk.Cook;
        _keys[UiActions.ReviewFinds] = () => _desk.Toggle(DayPage.Finds);
        _keys[UiActions.RingMap] = () =>
        {
            _desk.Close();
            Stores.Bay.Story.OpenMap();
        };
        _keys[UiActions.PriceBoard] = () => _desk.Toggle(DayPage.Prices);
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
        if (ClosePageOnEscape(@event))
        {
            GetViewport().SetInputAsHandled();
            return;
        }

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

    private bool ClosePageOnEscape(InputEvent input)
    {
        if (!Page.IsOpen || !input.IsActionPressed(UiActions.ReleaseMouse))
        {
            return false;
        }

        _desk.Close();
        return true;
    }
}
