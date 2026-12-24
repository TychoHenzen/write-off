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
    private const float WreckRadius = 5;
    private const float PlaceRadius = 10;
    private static readonly Color BandFill = new(0.12f, 0.17f, 0.22f);
    private static readonly Color StationColour = new(0.4f, 0.85f, 1);
    private static readonly Color WreckColour = new(0.75f, 0.78f, 0.8f);
    private static readonly Color PlaceColour = new(1, 0.65f, 0.2f);
    private static readonly Color ShuttleColour = new(0.5f, 1, 0.5f);
    private readonly CanvasItem _canvas;
    private readonly Rect2 _panel;
    private readonly Rect2 _inner;
    private readonly Font _font = ThemeDB.FallbackFont;
    private MapFrame _frame;

    /// <summary>A plot in <paramref name="panel"/>, with <paramref name="room"/> kept free at its sides.</summary>
    public MapPlot(CanvasItem canvas, Rect2 panel, Vector2 room)
    {
        (_canvas, _panel) = (canvas, panel);
        var top = new Vector2(room.X, room.Y * 2 + FontSize * 2);
        _inner = new Rect2(panel.Position + top, panel.Size - top - new Vector2(room.X, room.Y));
    }

    public void Draw(MapRegion band, IReadOnlyList<MapMark> marks)
    {
        _frame = MapFrame.Fit([.. band.Corners, .. marks.Select(mark => mark.At)], _inner.Size.ToNumerics());
        var low = At(band.Low);
        var ring = new Rect2(low, At(band.High) - low);
        _canvas.DrawRect(ring, BandFill);
        _canvas.DrawRect(ring, StationColour with { A = 0.5f }, false, 2);
        _canvas.DrawString(_font, low + new Vector2(8, FontSize + 4), "Middle band", fontSize: FontSize);
        foreach (var mark in marks.OrderBy(mark => mark.Kind))
        {
            Mark(mark, At(mark.At));
        }
    }

    private Vector2 At(System.Numerics.Vector2 metres)
    {
        var on = _frame.ToPanel(metres);
        return _inner.Position + new Vector2(on.X, on.Y);
    }

    private void Mark(MapMark mark, Vector2 at)
    {
        var colour = ColourOf(mark.Kind);
        switch (mark.Kind)
        {
            case MapMarkKind.Wreck:
                _canvas.DrawCircle(at, WreckRadius, colour);
                return;
            case MapMarkKind.Station:
                _canvas.DrawRect(new Rect2(at - Vector2.One * WreckRadius, Vector2.One * WreckRadius * 2), colour);
                break;
            case MapMarkKind.Shuttle:
                _canvas.DrawColoredPolygon(Triangle(at), colour);
                break;
            default:
                _canvas.DrawArc(at, PlaceRadius, 0, Mathf.Tau, 24, colour, 3);
                break;
        }

        Label(mark, at, colour);
    }

    private static Vector2[] Triangle(Vector2 at) =>
        [at + new Vector2(0, -PlaceRadius), at + (Vector2.One * PlaceRadius), at + new Vector2(-1, 1) * PlaceRadius];

    private static Color ColourOf(MapMarkKind kind) => kind switch
    {
        MapMarkKind.Station => StationColour,
        MapMarkKind.Shuttle => ShuttleColour,
        MapMarkKind.Wreck => WreckColour,
        _ => PlaceColour,
    };

    // A label goes to the right of its mark, and to the left where the panel's edge would cut it off. The shuttle's
    // goes above its mark and to the left, so it does not cover the label of the place beside it.
    private void Label(MapMark mark, Vector2 at, Color colour)
    {
        var width = _font.GetStringSize(mark.Label, HorizontalAlignment.Left, -1, FontSize).X;
        var gap = PlaceRadius * 1.5f;
        var fits = at.X + gap + width <= _panel.End.X - 8;
        var shuttle = mark.Kind == MapMarkKind.Shuttle;
        var x = fits && !shuttle ? at.X + gap : at.X - gap - width;
        var y = shuttle ? at.Y - gap : at.Y + (FontSize / 3f);
        _canvas.DrawString(_font, new Vector2(x, y), mark.Label, fontSize: FontSize, modulate: colour);
    }
}
