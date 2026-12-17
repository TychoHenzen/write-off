namespace WriteOff.Game.Hud;

/// <summary>
/// What a page of the day says: a headline, which the page shows large above everything else and which is empty for a
/// page that has none, and the small lines of the body below it.
/// </summary>
public readonly record struct PageText(string Headline, string Body)
{
    /// <summary>A page that has no headline, only <paramref name="body"/>.</summary>
    public static PageText Plain(string body) => new(string.Empty, body);
}
