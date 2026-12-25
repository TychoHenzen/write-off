namespace WriteOff.Core.Ships;

/// <summary>
/// A crew member's remains: a sealed suit clipped to a bunk, with a name tape on its sleeve when the crew member left
/// one. The chutes refuse them, and the recovery bay takes them.
/// </summary>
public static class Remains
{
    /// <summary>The look of a crew member's remains.</summary>
    public const string Look = "crew-remains";

    /// <summary>Whether <paramref name="part"/> is a crew member's remains.</summary>
    public static bool Is(Part part) => part.Look == Look;

    /// <summary>Whether <paramref name="piece"/> holds a crew member's remains, alone or joined to parts.</summary>
    public static bool In(Piece piece) => piece.Parts.Any(Is);

    /// <summary>Whether <paramref name="piece"/> is a crew member's remains and nothing else.</summary>
    public static bool Alone(Piece piece) => piece.Parts.Count == 1 && Is(piece.Parts[0]);

    /// <summary>
    /// The name on the ship's crew roster that the name tape of <paramref name="remains"/> matches, or null when the
    /// suit has no tape or the tape names nobody on the roster.
    /// </summary>
    public static string? NameOf(Part remains)
    {
        var tape = remains.Signs.Select(sign => sign.Text.Trim()).FirstOrDefault(text => text.Length > 0);
        return remains.Roster.FirstOrDefault(name => string.Equals(name, tape, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Whether a hard knock or a tearing pull has worn the remains, which they were not when found.</summary>
    public static bool IsStruck(Part remains) => remains.Condition < 1;

    /// <summary>Whether the lance cut the remains free, which leaves slag on the suit.</summary>
    public static bool IsCut(Part remains) => remains.Slag > 0;
}
