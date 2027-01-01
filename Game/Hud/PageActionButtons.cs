using System;
using System.Linq;
using Godot;

namespace WriteOff.Game.Hud;

/// <summary>Builds the focusable controls for a station page.</summary>
internal static class PageActionButtons
{
    public static void Build(HFlowContainer actions, PageText page, Action<StringName> pressed)
    {
        foreach (var child in actions.GetChildren())
        {
            actions.RemoveChild(child);
            child.QueueFree();
        }

        foreach (var action in page.Actions)
        {
            var button = new Button
            {
                Text = action.Label,
                Disabled = !action.Enabled,
                FocusMode = Control.FocusModeEnum.All,
                MouseFilter = Control.MouseFilterEnum.Stop,
            };
            button.Pressed += () => pressed(action.Action);
            actions.AddChild(button);
        }

        actions.GetChildren().OfType<Button>().FirstOrDefault(button => !button.Disabled)?.GrabFocus();
    }
}
