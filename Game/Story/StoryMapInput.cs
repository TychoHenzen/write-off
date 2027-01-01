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

        var marks = RingMap.Of(ring, RingMap.Scattered(desk.World, shuttle.Adrift(ring, desk.World)), desk.Log);
        desk.Map.Open(RingMap.Band(ring), shuttle.Flying ? [.. marks, RingMap.ShuttleAt(shuttle.InRing)] : marks);
        return true;
    }
    private bool ClosesMap(InputEvent input) => desk.Map.Visible
        && (input.IsActionPressed(UiActions.ReleaseMouse) || input.IsActionPressed(UiActions.RingMap));
}
