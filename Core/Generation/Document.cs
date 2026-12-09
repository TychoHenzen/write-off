namespace WriteOff.Core.Generation;

/// <summary>One log entry or message that a player can find in a wreck.</summary>
public sealed record Document(DocumentKind Kind, string Text)
{
    /// <summary>The document as a screen shows it: a heading that says what sort it is, then its words.</summary>
    public string Shown => string.Concat(
        Kind == DocumentKind.DamageControlLog ? "DAMAGE CONTROL LOG" : "CREW MESSAGE", "\n", Text);
}
