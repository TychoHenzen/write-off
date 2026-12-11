namespace WriteOff.Core.Ships;

/// <summary>A sign of the ship's past that a part carries.</summary>
public enum PartMark
{
    /// <summary>A fire blackened the part.</summary>
    Scorched,

    /// <summary>A fire melted the insulation off the cable.</summary>
    MeltedInsulation,

    /// <summary>Micrometeorites pitted the plate in its years adrift in the ring.</summary>
    Pitted,

    /// <summary>Ice crusted over the plate in its years adrift in the ring.</summary>
    IceCrust,

    /// <summary>The pipe leaked, and its fluid froze around the leak.</summary>
    FrozenLeak,
}
