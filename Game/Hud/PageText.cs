using System.Collections.Generic;
namespace WriteOff.Game.Hud;

/// <summary>
/// What a page of the day says: a headline, which the page shows large above everything else and which is empty for a
/// page that has none, and the small lines of the body below it. A notice, set off in the accent colour above the
/// body, tells what the player must not miss.
/// </summary>
public readonly record struct PageText(string Headline, string Body)
{
    /// <summary>The news above the body, or empty when there is none.</summary>
    public string Notice { get; init; } = string.Empty;

    /// <summary>The visible controls that can act on this page.</summary>
    public IReadOnlyList<PageAction> Actions { get; init; } = [];

    /// <summary>Structured station items, shown as separate cards when present.</summary>
    public IReadOnlyList<PageCard> Cards { get; init; } = [];

    /// <summary>A page that has no headline, only <paramref name="body"/>.</summary>
    public static PageText Plain(string body) => new(string.Empty, body);
}
