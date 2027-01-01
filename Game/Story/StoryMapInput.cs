using System.Collections.Generic;
using Godot;
using WriteOff.Core.Story;
using WriteOff.Game.Common;

namespace WriteOff.Game.Story;

internal sealed class StoryMapInput(StoryDesk desk, WriteOff.Core.Ring.RingLayout ring, ShuttleTrack shuttle)
{
    public bool Handle(InputEvent @event)
    {
        if (ClosesMap(@event))
        {
            desk.Map.Close();
            return true;
        }

        if (!@event.IsActionPressed(UiActions.RingMap))
        {
            return false;
        }

        desk.Map.Open(RingMap.Band(ring), Marks());
        return true;
    }
    public void Refresh()
    {
        if (desk.Map.Visible)
        {
            desk.Map.Refresh(Marks());
        }
    }

    private IReadOnlyList<MapMark> Marks()
    {
        var marks = RingMap.Of(ring, RingMap.Scattered(desk.World, shuttle.Adrift(ring, desk.World)), desk.Log);
        return shuttle.Flying ? [.. marks, RingMap.ShuttleAt(shuttle.InRing)] : marks;
    }

    private bool ClosesMap(InputEvent input) => desk.Map.Visible
        && (input.IsActionPressed(UiActions.ReleaseMouse) || input.IsActionPressed(UiActions.RingMap));
}
