using Godot;

namespace WriteOff.Game.Ship;

/// <summary>
/// Sets a label's words on a model's screen: wrapped a little inside the screen's width, top-aligned under its top
/// edge, and a few millimetres off its face so they do not flicker against it. When the words are taller than the
/// screen, the letters shrink until the block fits.
/// </summary>
public static class ScreenNote
{
    /// <summary>The share of the screen's width the words wrap at.</summary>
    public const float WidthShare = 0.92f;

    /// <summary>How far in front of the screen's face the label floats, in metres.</summary>
    public const float Lift = 0.005f;

    private const float StartPixelSize = 0.0012f;
    private const float LeastPixelSize = 0.0001f;
    private const float Shrink = 0.9f;
    private const float Inset = 0.03f;
    private const int FontSize = 64;
    private const int OutlineSize = 6;
    private const TextServer.LineBreakFlag Breaks = TextServer.LineBreakFlag.Mandatory
        | TextServer.LineBreakFlag.WordBound | TextServer.LineBreakFlag.Adaptive;

    /// <summary>
    /// Moves <paramref name="label"/>, which faces the bow, onto the front of <paramref name="screen"/>, the screen's
    /// bounds in the ship's frame, and sets its size and wrap width.
    /// </summary>
    public static Label3D Place(Label3D label, Aabb screen)
    {
        var width = screen.Size.X * WidthShare;
        var size = StartPixelSize;
        while (size > LeastPixelSize && HeightOf(label.Text, width / size) * size > screen.Size.Y * (1 - (2 * Inset)))
        {
            size *= Shrink;
        }

        label.PixelSize = size;
        label.OutlineSize = OutlineSize;
        label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        label.AutowrapTrimFlags = 0;
        label.Width = width / size;
        label.HorizontalAlignment = HorizontalAlignment.Left;
        label.VerticalAlignment = VerticalAlignment.Top;

        // Left-aligned words start at the label's middle, so the block moves back by half its width to sit centred.
        label.Offset = new Vector2(-label.Width / 2, 0);
        var top = screen.End.Y - (screen.Size.Y * Inset);
        label.Position = new Vector3(screen.GetCenter().X, top, screen.Position.Z - Lift);
        return label;
    }

    // The height in pixels of the words wrapped at a width in pixels, as the label lays them out.
    private static float HeightOf(string text, float width) => ThemeDB.FallbackFont
        .GetMultilineStringSize(text, HorizontalAlignment.Left, width, FontSize, brkFlags: Breaks).Y;
}
