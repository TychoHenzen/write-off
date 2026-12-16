using System;
using Godot;

namespace WriteOff.Game.Bay;

/// <summary>
/// The debug build's input action <c>dev_suit_air_low</c>, which drops the suit air at once to its last minutes, so a
/// capture or a smoke check reaches the rescue without waiting. It has no key, and <c>Data/controls.json</c> leaves it
/// out, so the help never lists it. The stores add this node in a debug build only, so a release export never has the
/// action.
/// </summary>
public partial class SuitAirDevKey : Node
{
    private const string SuitAirLow = "dev_suit_air_low";

    /// <summary>What a press of the action does.</summary>
    public required Action Pressed { get; init; }

    public override void _Ready()
    {
        if (!InputMap.HasAction(SuitAirLow))
        {
            InputMap.AddAction(SuitAirLow);
        }
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed(SuitAirLow))
        {
            Pressed();
        }
    }
}
