using WriteOff.Core.Ships;

namespace WriteOff.Core.Story;

/// <summary>What a part's evidence shows to a player who looks at it up close.</summary>
public static class ShownEvidence
{
    /// <summary>
    /// The items on <paramref name="part"/> that a player has seen: none while one of its signs that is on show is
    /// dark, since a screen with no power cell shows no words, and all of them otherwise.
    /// </summary>
    public static IReadOnlyList<string> On(Part part) =>
        part.Signs.Any(sign => sign.Facing != SignFacing.Stored && !sign.ShownOn(part)) ? [] : part.Evidence;
}
