namespace WriteOff.Core.Generation;

/// <summary>What a module, one section of a ship, is for.</summary>
public enum ModuleKind
{
    /// <summary>Where the ship is flown from.</summary>
    Bridge,

    /// <summary>Where the crew lives.</summary>
    Quarters,

    /// <summary>Holds the freight.</summary>
    Cargo,

    /// <summary>Makes the ship's power.</summary>
    Reactor,

    /// <summary>Pushes the ship along.</summary>
    Drive,

    /// <summary>Holds fluid in tanks.</summary>
    Tank,

    /// <summary>Houses passengers or settlers in rows of cabins.</summary>
    Cabins,

    /// <summary>Holds the drills and the ore bins of a mining rig.</summary>
    Rig,

    /// <summary>Holds a patrol ship's weapons and its cells.</summary>
    Armoury,

    /// <summary>The lounge of a yacht.</summary>
    Salon,

    /// <summary>The survey ship's laboratory.</summary>
    Lab,
}
