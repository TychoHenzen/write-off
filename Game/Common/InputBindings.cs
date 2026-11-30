using System.Collections.Frozen;
using System.Collections.Generic;
using Godot;
using WriteOff.Core.Controls;

namespace WriteOff.Game.Common;

/// <summary>Fills Godot's input map from the controls file, so the file is the only place keys are bound.</summary>
public static class InputBindings
{
    private static readonly FrozenDictionary<string, MouseButton> MouseButtons = new Dictionary<string, MouseButton>
    {
        ["MouseLeft"] = MouseButton.Left,
        ["MouseRight"] = MouseButton.Right,
        ["MouseMiddle"] = MouseButton.Middle,
        ["WheelUp"] = MouseButton.WheelUp,
        ["WheelDown"] = MouseButton.WheelDown,
    }.ToFrozenDictionary();

    /// <summary>Replaces each bound action in the input map with the keys the file gives it.</summary>
    /// <exception cref="System.IO.InvalidDataException">A key name is neither a key nor a mouse button.</exception>
    public static void Register(ControlBindings controls, string source)
    {
        foreach (var binding in controls.Actions)
        {
            if (InputMap.HasAction(binding.Action))
            {
                InputMap.EraseAction(binding.Action);
            }

            InputMap.AddAction(binding.Action);
            foreach (var key in binding.Keys)
            {
                InputMap.ActionAddEvent(binding.Action, ToEvent(key, source));
            }
        }
    }

    /// <summary>The keys of one action as the help overlay shows them, such as <c>W</c> or <c>Q / E</c>.</summary>
    public static string Describe(ActionBinding binding) => string.Join(" / ", binding.Keys);

    // ASSUMPTION: keys bind by physical position, so WASD sits under the same fingers on any keyboard layout. The
    // help shows the names from the file, which are the US-layout names of those positions.
    private static InputEvent ToEvent(string key, string source)
    {
        if (MouseButtons.TryGetValue(key, out var button))
        {
            return new InputEventMouseButton { ButtonIndex = button };
        }

        var keycode = OS.FindKeycodeFromString(key);
        if (keycode == Key.None)
        {
            throw new System.IO.InvalidDataException($"{source}: {key} is not a key or mouse button name");
        }

        return new InputEventKey { PhysicalKeycode = keycode };
    }
}
