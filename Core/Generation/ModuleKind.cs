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
}
