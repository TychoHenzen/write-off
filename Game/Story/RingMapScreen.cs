using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Story;
using WriteOff.Game.Common;

namespace WriteOff.Game.Story;

/// <summary>
/// The ring map: a panel in the middle of the screen, over a dimmed view, that shows the ring's middle band, the
/// station, each wreck adrift, each place a fragment named and the shuttle, seen from above. It sits on
/// a canvas layer of its own above the HUD, and takes the viewport's size, so nothing of the HUD shows through it.
/// </summary>
public partial class RingMapScreen : Control
{
    private const float PanelShare = 0.8f;
    private static readonly Vector2 Room = new(190, 40);
    private static readonly Color Dim = new(0, 0, 0, 0.92f);
    private static readonly Color PanelColour = new(0.03f, 0.06f, 0.1f);
    private static readonly Color Edge = new(0.4f, 0.85f, 1);
    private IReadOnlyList<MapMark> _marks = [];
    private MapRegion _band;
    private bool _helpShown;

    /// <summary>What the map shows now.</summary>
    public IReadOnlyList<MapMark> Marks => _marks;

    /// <summary>The HUD's help text, hidden while the map is up.</summary>
    public Control Help { get; set; } = null!;

    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        GetViewport().SizeChanged += Fit;
        Hide();
    }

    /// <summary>Shows the map of <paramref name="band"/> with <paramref name="marks"/>.</summary>
    public void Open(MapRegion band, IReadOnlyList<MapMark> marks)
    {
        (_band, _marks) = (band, marks);
        (_helpShown, Help.Visible) = (Help.Visible, false);
        InputOwnership.Open(nameof(RingMapScreen));
        Fit();
        Show();
    }

    /// <summary>Refreshes markers while the simulation runs behind the map.</summary>
    public void Refresh(IReadOnlyList<MapMark> marks)
    {
        if (!_marks.SequenceEqual(marks))
        {
            _marks = marks;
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
        var panel = new Rect2(screen * (1 - PanelShare) / 2, screen * PanelShare);
        DrawRect(panel, PanelColour);
        DrawRect(panel, Edge, false, 2);
        var font = ThemeDB.FallbackFont;
        DrawString(font, panel.Position + new Vector2(Room.Y, Room.Y + MapPlot.FontSize), "Ring map", fontSize: 36);
        if (_marks.Count > 0)
        {
            new MapPlot(this, panel, Room).Draw(_band, _marks);
        }
    }

    // The control takes the viewport's size itself, since an anchor alone leaves it with none until a layout runs.
    private void Fit()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        QueueRedraw();
    }
}
