using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Story;
using WriteOff.Game.Common;

namespace WriteOff.Game.Story;

internal sealed class RingMapPointer
{
    private Vector2? _dragStart;
    private bool _dragMoved;
    public MapMark? Selected { get; private set; }
    public event Action<MapMark?>? SelectionChanged;

    public void Refresh(IReadOnlyList<MapMark> marks)
    {
        if (Selected is { } selected && marks.All(mark => mark.Id != selected.Id))
        {
            Select(null);
        }
    }

    public MapFrame? Handle(
        InputEvent input,
        MapPlotProjection projection,
        MapFrame? frame,
        IReadOnlyList<MapMark> marks)
    {
        if (input is InputEventMouseButton button && button.ButtonIndex == MouseButton.Left)
        {
            LeftButton(button, projection, marks);
        }

        if (input is InputEventMouseButton wheel && frame is { } current)
        {
            frame = Zoom(wheel, projection, current);
        }

        if (input is InputEventMouseMotion motion && frame is { } view && _dragStart is { } start)
        {
            _dragMoved |= start.DistanceTo(motion.Position) >= 8;
            if (_dragMoved)
            {
                frame = view.Pan(motion.Relative.ToNumerics());
            }
        }

        return frame;
    }

    private void LeftButton(
        InputEventMouseButton button,
        MapPlotProjection projection,
        IReadOnlyList<MapMark> marks)
    {
        if (button.Pressed)
        {
            (_dragStart, _dragMoved) = (button.Position, false);
            return;
        }

        if (_dragStart is { } start && !_dragMoved && start.DistanceTo(button.Position) < 8)
        {
            Select(projection.Nearest(marks, button.Position, 14));
        }

        _dragStart = null;
    }

    private void Select(MapMark? mark)
    {
        Selected = mark;
        SelectionChanged?.Invoke(mark);
    }

    private static MapFrame Zoom(InputEventMouseButton button, MapPlotProjection projection, MapFrame frame)
    {
        var factor = button.ButtonIndex switch
        {
            MouseButton.WheelUp => 1.2f,
            MouseButton.WheelDown => 1 / 1.2f,
            _ => 1
        };
        return factor == 1 ? frame : frame.Zoom(projection.PlotAt(button.Position).ToNumerics(), factor);
    }
}
