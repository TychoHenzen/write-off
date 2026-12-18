namespace WriteOff.Core.Grappling;

/// <summary>Whether the grapple can take the piece in its sight, and why not.</summary>
public enum HookVerdict
{
    /// <summary>A free piece light enough to move.</summary>
    Hookable,

    /// <summary>The ship itself, or a piece still joined to it. The tractor beams hold it.</summary>
    HeldByBeams,

    /// <summary>A free piece heavier than the grapple can move.</summary>
    TooHeavy,

    /// <summary>A component still joined to the ship. Pulling on it tears its joints out one at a time.</summary>
    Tearable,
}
