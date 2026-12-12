namespace WriteOff.Core.Generation;

/// <summary>The notes the station's previous owner left, word for word as the owner approved them.</summary>
internal static class PreviousOwnerNotes
{
    /// <summary>The first note: it asks for an early-era Halvorsen Yards hauler.</summary>
    public static readonly IReadOnlyList<Document> First =
    [
        new(
            DocumentKind.Note,
            "That's the fourth Halvorsen with the same signature on the dump tag. Who signs off on that many ships?"),
    ];
}
