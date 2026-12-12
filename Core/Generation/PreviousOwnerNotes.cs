namespace WriteOff.Core.Generation;

/// <summary>
/// The notes the station's previous owner left, word for word as the owner approved them, and which seed's ship holds
/// each one.
/// </summary>
internal static class PreviousOwnerNotes
{
    private const string First =
        "That's the fourth Halvorsen with the same signature on the dump tag. Who signs off on that many ships?";

    private static readonly IReadOnlyList<Document> None = [];

    // ASSUMPTION: only the first note's words are wired in so far, so every other seed holds no note until its text is
    // added to this table, because the owner approved all ten notes but nothing yet gives the other nine a seed.
    // ASSUMPTION: the first note is on seed 1, because an odd seed gives Halvorsen Yards, seed 1 is the first hauler
    // the bay docks, and the first note asks for an early-era Halvorsen Yards hauler.
    private static readonly Dictionary<int, IReadOnlyList<Document>> BySeed = new()
    {
        [1] = [new(DocumentKind.Note, First)],
    };

    /// <summary>The notes the ship built from <paramref name="seed"/> holds, none for a seed no note asks for.</summary>
    public static IReadOnlyList<Document> Of(int seed) => BySeed.GetValueOrDefault(seed, None);
}
