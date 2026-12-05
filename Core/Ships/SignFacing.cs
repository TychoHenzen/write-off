namespace WriteOff.Core.Ships;

/// <summary>Which way a sign painted on the ship faces.</summary>
public enum SignFacing
{
    /// <summary>Floats over the ship and turns to face whoever looks at it.</summary>
    Up,

    /// <summary>Flat, read from the bow side.</summary>
    Fore,

    /// <summary>Flat, read from the stern side.</summary>
    Aft,
}
