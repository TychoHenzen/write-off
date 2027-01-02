using System;
using System.Linq;
using Godot;

namespace WriteOff.Game.Hud;

/// <summary>Builds the focusable controls for a station page.</summary>
internal static class PageActionButtons
{
    public static void Build(HFlowContainer actions, PageText page, Action<StringName> pressed)
    {
        var focused = actions.GetChildren().OfType<Button>().FirstOrDefault(button => button.HasFocus())?.Text;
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
            button.AddThemeStyleboxOverride("focus", FocusStyle());
            button.Pressed += () => pressed(action.Action);
            actions.AddChild(button);
        }

        var enabled = actions.GetChildren().OfType<Button>().Where(button => !button.Disabled).ToList();
        (enabled.FirstOrDefault(button => button.Text == focused) ?? enabled.FirstOrDefault())?.GrabFocus();
    }

    private static StyleBoxFlat FocusStyle() => new()
    {
        DrawCenter = false,
        BorderColor = new Color(1f, 0.84f, 0.5f),
        BorderWidthBottom = 2,
        BorderWidthLeft = 2,
        BorderWidthRight = 2,
        BorderWidthTop = 2,
    };
}
