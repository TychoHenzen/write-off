namespace WriteOff.Core.Saves;

/// <summary>Everything a save holds: the station's day, the wreck and pieces, the ring and the player.</summary>
public sealed record SavedGame
{
    /// <summary>The layout of a save file. A file of another layout is not loaded.</summary>
    public const int CurrentVersion = 1;

    public required int Version { get; init; }

    /// <summary>The local time the player saved.</summary>
    public required DateTime SavedAt { get; init; }

    public required SavedStation Station { get; init; }

    public required SavedBay Bay { get; init; }

    /// <summary>The wrecks adrift, or null while the shuttle has not yet flown out to them.</summary>
    public SavedRing? Ring { get; init; }

    /// <summary>Where the player floats, and how they move.</summary>
    public required SavedBody Player { get; init; }

    /// <summary>
    /// The seed the game's world was built from, which says which wreck holds which fragment. A save made before the
    /// seed was kept has none, and loads into the world of <c>Data/story.json</c>.
    /// </summary>
    public int? WorldSeed { get; init; }

    /// <summary>The ids of the story fragments the player has read, which put places on the ring map.</summary>
    public IReadOnlyList<string> Read { get; init; } = [];

    /// <summary>The evidence board. A save from before the board holds an empty one.</summary>
    public SavedBoard Board { get; init; } = new();
}
