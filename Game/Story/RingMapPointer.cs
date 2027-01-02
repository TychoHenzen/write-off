using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Story;
using WriteOff.Game.Common;

namespace WriteOff.Game.Story;

internal readonly record struct RingMapPointerContext(
    MapPlotProjection Projection,
    MapFrame? Frame,
    IReadOnlyList<MapMark> Marks);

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

    public MapFrame? Handle(InputEvent input, RingMapPointerContext context) => input switch
    {
        InputEventMouseButton { ButtonIndex: MouseButton.Left } button => HandleLeft(button, context),
        InputEventMouseButton wheel when context.Frame is { } frame => Zoom(wheel, context.Projection, frame),
        InputEventMouseMotion motion => Pan(motion, context),
        _ => context.Frame
    };

    private MapFrame? HandleLeft(InputEventMouseButton button, RingMapPointerContext context)
    {
        LeftButton(button, context.Projection, context.Marks);
        return context.Frame;
    }

    private MapFrame? Pan(InputEventMouseMotion motion, RingMapPointerContext context)
    {
        if (context.Frame is not { } frame || _dragStart is not { } start)
        {
            return context.Frame;
        }

        _dragMoved |= start.DistanceTo(motion.Position) >= 8;
        return _dragMoved ? frame.Pan(motion.Relative.ToNumerics()) : frame;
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
