using Godot;

namespace WriteOff.Game.Hud;

/// <summary>Creates one bordered station card with its selected state visible.</summary>
internal static class PageCardPanel
{
    public static PanelContainer Of(PageCard card)
    {
        var heading = new Label { Text = card.Heading, AutowrapMode = TextServer.AutowrapMode.WordSmart };
        heading.AddThemeFontSizeOverride("font_size", 18);
        var content = new VBoxContainer();
        content.AddChild(heading);
        var details = new Label { Text = card.Details, AutowrapMode = TextServer.AutowrapMode.WordSmart };
        details.AddThemeFontSizeOverride("font_size", 14);
        content.AddChild(details);
        var panel = new PanelContainer
        {
            CustomMinimumSize = new Vector2(320, 60),
            MouseFilter = Control.MouseFilterEnum.Ignore,
            Modulate = card.Selected ? new Color(1, 0.84f, 0.5f) : Colors.White,
        };
        panel.AddThemeStyleboxOverride("panel", Style());
        panel.AddChild(content);
        return panel;
    }

    private static StyleBoxFlat Style() => new()
    {
        BgColor = new Color(0.055f, 0.07f, 0.085f, 1),
        BorderColor = new Color(0.26f, 0.38f, 0.5f, 1),
        BorderWidthBottom = 1,
        BorderWidthLeft = 1,
        BorderWidthRight = 1,
        BorderWidthTop = 1,
        CornerRadiusBottomLeft = 5,
        CornerRadiusBottomRight = 5,
        CornerRadiusTopLeft = 5,
        CornerRadiusTopRight = 5,
        ContentMarginBottom = 2,
        ContentMarginLeft = 12,
        ContentMarginRight = 12,
        ContentMarginTop = 2,
    };
}
