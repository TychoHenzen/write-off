using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Story;
using WriteOff.Game.Common;

namespace WriteOff.Game.Story;

/// <summary>Draws the ring, the marks and the labels of the ring map in a panel, each label inside it.</summary>
internal sealed class MapPlot
{
    internal const int FontSize = 18;
    private readonly CanvasItem _canvas;
    private readonly Rect2 _panel;
    private readonly MapPlotProjection _projection;
    private readonly Font _font = ThemeDB.FallbackFont;

    /// <summary>A plot in <paramref name="panel"/>, with <paramref name="room"/> kept free at its sides.</summary>
    public MapPlot(CanvasItem canvas, Rect2 panel, Vector2 room)
    {
        (_canvas, _panel) = (canvas, panel);
        _projection = new MapPlotProjection(panel, room);
    }

    public MapFrame? ViewFrame
    {
        get => _projection.Frame;
        set => _projection.Frame = value;
    }

    public void Draw(MapRegion band, IReadOnlyList<MapMark> marks, string? selectedId = null)
    {
        _projection.Frame ??= MapFrame.Fit([.. band.Corners, .. marks.Select(mark => mark.At)],
            _projection.Room.ToNumerics());
        var boundary = band.Corners.Select(At).ToArray();
        _canvas.DrawColoredPolygon(boundary, MapPlotSymbols.Band);
        _canvas.DrawPolyline([.. boundary, boundary[0]], MapPlotSymbols.StationOutline, 2);
        foreach (var mark in marks.OrderBy(mark => mark.Kind))
        {
            var at = At(mark.At);
            Mark(mark, at);
            if (mark.Id == selectedId)
            {
                _canvas.DrawArc(at, MapPlotSymbols.PlaceRadius * 1.8f, 0, Mathf.Tau, 32, MapPlotSymbols.Selected, 2);
            }
        }
    }

    private Vector2 At(System.Numerics.Vector2 metres)
    {
        return _projection.ScreenAt(metres);
    }

    private void Mark(MapMark mark, Vector2 at)
    {
        var colour = MapPlotSymbols.ColourOf(mark.Kind);
        switch (mark.Kind)
        {
            case MapMarkKind.Wreck:
                _canvas.DrawCircle(at, MapPlotSymbols.WreckRadius, colour);
                return;
            case MapMarkKind.Station:
                _canvas.DrawRect(new Rect2(at - Vector2.One * MapPlotSymbols.WreckRadius,
                    Vector2.One * MapPlotSymbols.WreckRadius * 2), colour);
                break;
            case MapMarkKind.Shuttle:
                _canvas.DrawColoredPolygon(MapPlotSymbols.Triangle(at, mark.HeadingRadians), colour);
                break;
            default:
                _canvas.DrawArc(at, MapPlotSymbols.PlaceRadius, 0, Mathf.Tau, 24, colour, 3);
                break;
        }

        Label(mark, at, colour);
    }

    // A label goes to the right of its mark, and to the left where the panel's edge would cut it off. The shuttle's
    // goes above its mark and to the left, so it does not cover the label of the place beside it.
    private void Label(MapMark mark, Vector2 at, Color colour)
    {
        var width = _font.GetStringSize(mark.Label, HorizontalAlignment.Left, -1, FontSize).X;
        var gap = MapPlotSymbols.PlaceRadius * 1.5f;
        var fits = at.X + gap + width <= _panel.End.X - 8;
        var shuttle = mark.Kind == MapMarkKind.Shuttle;
        var x = fits && !shuttle ? at.X + gap : at.X - gap - width;
        var y = shuttle ? at.Y - gap : at.Y + (FontSize / 3f);
        _canvas.DrawString(_font, new Vector2(x, y), mark.Label, fontSize: FontSize, modulate: colour);
    }
}
