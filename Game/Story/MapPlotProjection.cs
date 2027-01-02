using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Story;

namespace WriteOff.Game.Story;

internal sealed class MapPlotProjection
{
    private readonly Rect2 _inner;
    public static Rect2 PanelFor(Vector2 screen, float share) => new(screen * (1 - share) / 2, screen * share);
    public static Vector2 ScreenAt(Vector2 viewport, float share, Vector2 room, MapFrame frame, System.Numerics.Vector2 at) =>
        new MapPlotProjection(PanelFor(viewport, share), room) { Frame = frame }.ScreenAt(at);

    public MapPlotProjection(Rect2 panel, Vector2 room)
    {
        var top = new Vector2(room.X, room.Y * 2 + MapPlot.FontSize * 2);
        _inner = new Rect2(panel.Position + top, panel.Size - top - new Vector2(room.X, room.Y));
    }

    public Vector2 Room => _inner.Size;
    public MapFrame? Frame { get; set; }

    public Vector2 ScreenAt(System.Numerics.Vector2 metres)
    {
        var on = Frame!.Value.ToPanel(metres);
        return _inner.Position + new Vector2(on.X, on.Y);
    }

    public Vector2 PlotAt(Vector2 screen) => screen - _inner.Position;

    public MapMark? Nearest(IReadOnlyList<MapMark> marks, Vector2 screen, float reach) =>
        Frame is null ? null : marks.Select(mark => (Mark: mark, Distance: ScreenAt(mark.At).DistanceTo(screen)))
            .Where(item => item.Distance <= reach)
            .OrderBy(item => item.Distance)
            .Select(item => (MapMark?)item.Mark)
            .FirstOrDefault();
}
