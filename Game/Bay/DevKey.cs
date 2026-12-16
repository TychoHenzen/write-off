using System;
using Godot;

namespace WriteOff.Game.Bay;

/// <summary>
/// One input action of the debug build, such as <c>dev_suit_air_low</c>, <c>dev_stores_20_days</c> or
/// <c>dev_sort_stock</c>, which sets the bay up at once so a capture or a smoke check reaches a state without
/// waiting. It has no key, and <c>Data/controls.json</c> leaves it out, so the help never lists it. The stores add
/// this node in a debug build only, so a release export never has the action.
/// </summary>
public partial class DevKey : Node
{
    /// <summary>Adds a key for the action <paramref name="inputAction"/> under <paramref name="parent"/>.</summary>
    public static void AddTo(Node parent, string inputAction, Action pressed) =>
        parent.AddChild(new DevKey { InputAction = inputAction, Pressed = pressed });

    /// <summary>The name of the input action, which a shot's "press" list or a smoke check sends.</summary>
    public required string InputAction { get; init; }

    /// <summary>What a press of the action does.</summary>
    public required Action Pressed { get; init; }

    public override void _Ready()
    {
        if (!InputMap.HasAction(InputAction))
        {
            InputMap.AddAction(InputAction);
        }
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed(InputAction))
        {
            Pressed();
        }
    }
}
