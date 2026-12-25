namespace WriteOff.Core.Sorting;

/// <summary>What a drop point takes.</summary>
public enum DropKind
{
    /// <summary>One material stream, graded by purity.</summary>
    Bin,

    /// <summary>Intact components: one part each, drained, and never cut by the lance.</summary>
    PartsRack,

    /// <summary>Anything at all, paid as mixed scrap.</summary>
    MixedChute,

    /// <summary>No pieces: it shows the fluids the drain kit pumped into the station's tanks.</summary>
    TankFarm,

    /// <summary>One part of several materials at a time, taken apart, with each material sent to its own bin.</summary>
    StripBench,

    /// <summary>A part pulled from a wreck, waiting to be installed in the station.</summary>
    WorkshopBench,

    /// <summary>The hopper of the shredder: anything tipped in waits there until a night the shredder runs.</summary>
    Shredder,

    /// <summary>Crew remains, one each, which the Reserve office pays a fee for.</summary>
    RecoveryBay,

    /// <summary>Reactor cores, which the licensed handler pays a bounty for and the broker offers more for.</summary>
    HazmatLocker,
}
