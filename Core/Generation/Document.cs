namespace WriteOff.Core.Generation;

/// <summary>One log entry or message that a player can find in a wreck.</summary>
public sealed record Document(DocumentKind Kind, string Text)
{
    /// <summary>The id of the story fragment this document is, or null for a ship's own paper.</summary>
    public string? Fragment { get; init; }

    /// <summary>The document as a screen shows it: a heading that says what sort it is, then its words.</summary>
    public string Shown => string.Concat(Heading, "\n", Text);

    private string Heading => Kind switch
    {
        DocumentKind.DamageControlLog => "DAMAGE CONTROL LOG",
        DocumentKind.Note => "NOTE",
        DocumentKind.MaintenanceRecord => "MAINTENANCE RECORD",
        DocumentKind.NavHistory => "NAV HISTORY",
        DocumentKind.Photo => "PHOTO",
        DocumentKind.Manifest => "MANIFEST",
        DocumentKind.CrewRoster => "CREW ROSTER",
        _ => "CREW MESSAGE",
    };
}
