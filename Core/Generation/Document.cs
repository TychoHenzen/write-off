namespace WriteOff.Core.Generation;

/// <summary>One log entry or message that a player can find in a wreck.</summary>
public sealed record Document(DocumentKind Kind, string Text);
