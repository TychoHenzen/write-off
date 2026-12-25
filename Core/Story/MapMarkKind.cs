namespace WriteOff.Core.Story;

/// <summary>What a mark on the ring map stands for.</summary>
public enum MapMarkKind
{
    /// <summary>The player's own station.</summary>
    Station,

    /// <summary>A wreck adrift in the ring.</summary>
    Wreck,

    /// <summary>A place a fragment has named.</summary>
    Place,

    /// <summary>The player's shuttle, while it flies in the ring.</summary>
    Shuttle,
}
