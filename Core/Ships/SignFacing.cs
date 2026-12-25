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

    /// <summary>A small mark by a fitting that turns to face whoever looks at it.</summary>
    Tag,

    /// <summary>Flat, read from above, the words running from bow to stern.</summary>
    Topside,

    /// <summary>Flat, read from below, the words running from stern to bow.</summary>
    Underside,

    /// <summary>
    /// Flat, read from below like <see cref="Underside"/>, but in small letters that fit the underside of a small part,
    /// such as the lid of a junction box.
    /// </summary>
    Lid,

    /// <summary>Held on the part but drawn nowhere, such as the records stored on a data core.</summary>
    Stored,
}
