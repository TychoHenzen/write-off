using Godot;
using WriteOff.Core.Survival;
using WriteOff.Game.Common;

namespace WriteOff.Game.Player;

/// <summary>
/// Three input actions of the debug build, <c>dev_tired_mild</c>, <c>dev_tired_heavy</c> and <c>dev_tired_severe</c>,
/// that each put the player at the start of the next wave's announcement at that level of tiredness. A shot's "press"
/// list in the capture tool can send them, so a tired view is captured without waiting hours: the wave starts
/// <c>announce_seconds</c> later. They have no key, and <c>Data/controls.json</c> leaves them out, so the help never
/// lists them. The driver adds this node in a debug build only, so a release export never has the actions.
/// </summary>
public partial class TirednessDevKeys : Node
{
    private const string Mild = "dev_tired_mild";
    private const string Heavy = "dev_tired_heavy";
    private const string Severe = "dev_tired_severe";

    private TirednessTunables _tunables = null!;

    /// <summary>The driver whose time awake the keys set.</summary>
    public required TirednessDriver Driver { get; init; }

    public override void _Ready()
    {
        _tunables = DataFiles.Load<TirednessTunables>("tiredness.json");
        foreach (var action in new[] { Mild, Heavy, Severe })
        {
            if (!InputMap.HasAction(action))
            {
                InputMap.AddAction(action);
            }
        }
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (StartOfLevel(@event) is { } after)
        {
            Driver.SetAwakeSeconds(WaveSchedule.NextAnnouncement(_tunables, after));
        }
    }

    // The seconds awake at which the level the player asked for begins, and null for any other event.
    private double? StartOfLevel(InputEvent @event)
    {
        if (@event.IsActionPressed(Mild))
        {
            return _tunables.MildAfterSeconds;
        }

        if (@event.IsActionPressed(Heavy))
        {
            return _tunables.HeavyAfterSeconds;
        }

        return @event.IsActionPressed(Severe) ? _tunables.SevereAfterSeconds : null;
    }
}
