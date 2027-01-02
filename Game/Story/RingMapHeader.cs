using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Story;

namespace WriteOff.Game.Story;

internal static class RingMapHeader
{
    private const float Margin = 40;
    public static readonly Color Edge = new(0.4f, 0.85f, 1);

    public static void Draw(CanvasItem canvas, Rect2 panel, IReadOnlyList<MapMark> marks, MapMark? selected)
    {
        var font = ThemeDB.FallbackFont;
        canvas.DrawString(font, panel.Position + new Vector2(Margin, Margin + MapPlot.FontSize), "Ring map",
            fontSize: 36);
        canvas.DrawString(font, panel.Position + new Vector2(Margin, Margin + MapPlot.FontSize * 2), "Middle band",
            fontSize: MapPlot.FontSize);
        DrawWaypoint(canvas, panel, font, marks, selected);
    }

    private static void DrawWaypoint(CanvasItem canvas, Rect2 panel, Font font, IReadOnlyList<MapMark> marks,
        MapMark? selected)
    {
        if (selected is not { } target ||
            marks.FirstOrDefault(mark => mark.Kind == MapMarkKind.Shuttle) is not { Kind: MapMarkKind.Shuttle } shuttle)
        {
            return;
        }

        var offset = target.At - shuttle.At;
        var bearing = Mathf.RadToDeg(Mathf.Atan2(offset.X, -offset.Y));
        var wording = FormattableString.Invariant($"{target.Label}  {offset.Length():0} m  bearing {bearing:0} deg");
        canvas.DrawString(font, panel.Position + new Vector2(Margin, Margin + MapPlot.FontSize * 3), wording,
            fontSize: MapPlot.FontSize, modulate: Edge);
    }
}
