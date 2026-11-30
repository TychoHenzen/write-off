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
}
