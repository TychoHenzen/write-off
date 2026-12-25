using Godot;
using WriteOff.Game.Common;

namespace WriteOff.Game.Bay;

/// <summary>
/// The two keys that work the berth: one docks the next hauler, the other empties the jaws. The breaking bay adds this
/// node as its child, so the keys reach the berth wherever the bay is the running scene or a smoke scene.
/// </summary>
public partial class BerthKeys : Node
{
    /// <summary>Adds the keys of <paramref name="berth"/> under <paramref name="parent"/>.</summary>
    public static void AddTo(Node parent, Berth berth) => parent.AddChild(new BerthKeys { Berth = berth });

    /// <summary>The berth the keys work.</summary>
    public required Berth Berth { get; init; }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed(UiActions.NextHauler))
        {
            Berth.DockNext();
        }

        if (@event.IsActionPressed(UiActions.ClearBerth))
        {
            Berth.Clear();
        }
    }
}
