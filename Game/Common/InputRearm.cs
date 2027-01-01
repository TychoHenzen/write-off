using System.Collections.Generic;
using System.Linq;
using Godot;

namespace WriteOff.Game.Common;

/// <summary>Gameplay actions held when an overlay closes must be released before they can act again.</summary>
internal sealed class InputRearm
{
    private readonly HashSet<StringName> _held = [];

    public void CaptureHeld(IReadOnlyCollection<StringName> overlayActions)
    {
        _held.Clear();
        foreach (var action in InputMap.GetActions())
        {
            if (Input.IsActionPressed(action) && !overlayActions.Contains(action))
            {
                _held.Add(action);
            }
        }
    }

    public void ReleaseIdle() => _held.RemoveWhere(action => !Input.IsActionPressed(action));

    public bool Allows(StringName action)
    {
        ReleaseIdle();
        return !_held.Contains(action);
    }

    public bool Blocks(InputEvent input)
    {
        // Physical release events re-arm before a new press, including a remapped key or mouse button.
        _held.RemoveWhere(action => input.IsActionReleased(action) && !Input.IsActionPressed(action));
        return _held.Any(action => input.IsActionPressed(action));
    }
}
