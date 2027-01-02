using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Story;
using WriteOff.Game.Common;

namespace WriteOff.Game.Story;

/// <summary>The ring map panel, above the HUD, showing the middle band and live navigation marks.</summary>
public partial class RingMapScreen : Control
{
    private const float PanelShare = 0.8f;
    private static readonly Vector2 Room = new(190, 40);
    private static readonly Color Dim = new(0, 0, 0, 0.92f);
    private static readonly Color PanelColour = new(0.03f, 0.06f, 0.1f);
    private IReadOnlyList<MapMark> _marks = [];
    private MapRegion _band;
    private bool _helpShown;
    private MapFrame? _viewFrame;
    private readonly RingMapPointer _pointer = new();
    private RingMapHeader _header = null!;
    /// <summary>What the map shows now.</summary>
    public IReadOnlyList<MapMark> Marks => _marks;
    internal MapFrame? ViewFrame => _viewFrame;
    public event Action<MapMark?>? SelectionChanged
    {
        add => _pointer.SelectionChanged += value;
        remove => _pointer.SelectionChanged -= value;
    }
    /// <summary>The selected destination, while that target remains in the live world.</summary>
    public MapMark? Selected => _pointer.Selected;
    internal Vector2 ScreenPoint(MapMark mark) => Projection().ScreenAt(mark.At);
    /// <summary>The HUD's help text, hidden while the map is up.</summary>
    public Control Help { get; set; } = null!;
    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Stop;
        GetViewport().SizeChanged += QueueRedraw;
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        _header = new RingMapHeader(this);
        Hide();
    }
    /// <summary>Shows the map of <paramref name="band"/> with <paramref name="marks"/>.</summary>
    public void Open(MapRegion band, IReadOnlyList<MapMark> marks)
    {
        (_band, _marks, _viewFrame) = (band, marks, null);
        _pointer.Refresh(marks);
        (_helpShown, Help.Visible) = (Help.Visible, false);
        InputOwnership.Open(nameof(RingMapScreen), mouse: true);
        Show();
    }

    /// <summary>Refreshes markers while the simulation runs behind the map.</summary>
    public void Refresh(IReadOnlyList<MapMark> marks)
    {
        if (!_marks.SequenceEqual(marks))
        {
            _marks = marks;
            _pointer.Refresh(marks);
            QueueRedraw();
        }
    }

    /// <summary>Hides the map and puts the help text back as it was.</summary>
    public void Close()
    {
        Hide();
        Help.Visible = _helpShown;
        InputOwnership.Close(nameof(RingMapScreen));
    }

    public override void _Draw()
    {
        var screen = GetViewportRect().Size;
        DrawRect(new Rect2(Vector2.Zero, screen), Dim);
        var panel = MapPlotProjection.PanelFor(screen, PanelShare);
        DrawRect(panel, PanelColour);
        DrawRect(panel, RingMapHeader.Edge, false, 2);
        _header.Marks = _marks;
        _header.Draw(panel, _pointer.Selected);
        if (_marks.Count > 0)
        {
            var plot = new MapPlot(this, panel, Room) { ViewFrame = _viewFrame };
            plot.Draw(_band, _marks, _pointer.Selected?.Id);
            _viewFrame = plot.ViewFrame;
        }
    }

    public override void _GuiInput(InputEvent @event)
    {
        _viewFrame = _pointer.Handle(@event, new RingMapPointerContext(Projection(), _viewFrame, _marks));
        AcceptEvent();
        QueueRedraw();
    }

    private MapPlotProjection Projection() =>
        new(MapPlotProjection.PanelFor(GetViewportRect().Size, PanelShare), Room) { Frame = _viewFrame };
}
