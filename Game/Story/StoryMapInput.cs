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
        if (desk.Map.Visible || shuttle.Waypoint is not null)
        {
            desk.Map.Refresh(Marks());
        }
    }

    private IReadOnlyList<MapMark> Marks()
    {
        var adrift = shuttle.Adrift(ring, desk.World);
        var marks = RingMap.Of(new RingMap.Snapshot(
            ring,
            RingMap.Scattered(desk.World, adrift),
            desk.Log,
            adrift));
        return shuttle.Flying ? [.. marks, RingMap.ShuttleAt(shuttle.InRing, shuttle.HeadingRadians)] : marks;
    }

    private bool ClosesMap(InputEvent input) => desk.Map.Visible
        && (input.IsActionPressed(UiActions.ReleaseMouse) || input.IsActionPressed(UiActions.RingMap));
}
