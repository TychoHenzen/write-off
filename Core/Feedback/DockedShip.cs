namespace WriteOff.Core.Feedback;

/// <summary>The ship in the jaws as a report names it, so a reader can tell which ship the report is about.</summary>
public sealed record DockedShip
{
    /// <summary>
    /// The ship's name: the nameplate of a generated hauler, such as "Halvorsen Yards, early, 55 m", or the name of a
    /// hand-built ship.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// The seed the hauler was generated from, the one the HUD shows before its nameplate, or null for a hand-built
    /// ship, which has none.
    /// </summary>
    public int? Seed { get; init; }
}
