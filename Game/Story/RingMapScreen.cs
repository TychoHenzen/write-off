using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Story;

namespace WriteOff.Game.Story;

/// <summary>
/// The ring map over the whole screen: the station, each wreck adrift and each place a fragment named, seen from
/// above the ring's plane and scaled so every mark fits.
/// </summary>
public partial class RingMapScreen : Control
{
    private const float Margin = 120;
    private const float WreckRadius = 5;
    private const float PlaceRadius = 10;
    private const int FontSize = 18;
    private static readonly Color Backdrop = new(0.02f, 0.04f, 0.07f, 0.92f);
    private static readonly Color StationColour = new(0.4f, 0.85f, 1);
    private static readonly Color WreckColour = new(0.75f, 0.78f, 0.8f);
    private static readonly Color PlaceColour = new(1, 0.65f, 0.2f);
    private IReadOnlyList<MapMark> _marks = [];

    /// <summary>What the map shows now.</summary>
    public IReadOnlyList<MapMark> Marks => _marks;

    public override void _Ready()
    {
        SetAnchorsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Ignore;
        Hide();
    }

    /// <summary>Shows the map with <paramref name="marks"/>.</summary>
    public void Open(IReadOnlyList<MapMark> marks)
    {
        _marks = marks;
        Show();
        QueueRedraw();
    }

    public override void _Draw()
    {
        var font = ThemeDB.FallbackFont;
        DrawRect(new Rect2(Vector2.Zero, Size), Backdrop);
        DrawString(font, new Vector2(Margin / 2, Margin / 2), "Ring map", fontSize: FontSize * 2);
        foreach (var mark in _marks)
        {
            Mark(mark, Screen(mark), font);
        }
    }

    private void Mark(MapMark mark, Vector2 at, Font font)
    {
        if (mark.Kind == MapMarkKind.Wreck)
        {
            DrawCircle(at, WreckRadius, WreckColour);
            return;
        }

        var station = mark.Kind == MapMarkKind.Station;
        var colour = station ? StationColour : PlaceColour;
        if (station)
        {
            DrawRect(new Rect2(at - (Vector2.One * WreckRadius), Vector2.One * WreckRadius * 2), colour);
        }
        else
        {
            DrawArc(at, PlaceRadius, 0, Mathf.Tau, 24, colour, 3);
        }

        var beside = at + new Vector2(PlaceRadius * 1.5f, FontSize / 3f);
        DrawString(font, beside, mark.Label, fontSize: FontSize, modulate: colour);
    }

    // The marks' bounds fill the screen inside the margin, with one scale on both axes so the ring is not stretched.
    private Vector2 Screen(MapMark mark)
    {
        var low = new Vector2(_marks.Min(m => m.At.X), _marks.Min(m => m.At.Y));
        var high = new Vector2(_marks.Max(m => m.At.X), _marks.Max(m => m.At.Y));
        var room = Size - (Vector2.One * Margin * 2);
        var span = new Vector2(Math.Max(1, high.X - low.X), Math.Max(1, high.Y - low.Y));
        var scale = Math.Min(room.X / span.X, room.Y / span.Y);
        var offset = (Size - (span * scale)) / 2;
        return offset + ((new Vector2(mark.At.X, mark.At.Y) - low) * scale);
    }
}
