namespace WriteOff.Core.Trade;

/// <summary>One press of the keys that move the cursor of the supply screen.</summary>
public enum CursorStep
{
    /// <summary>To the need above.</summary>
    Up,

    /// <summary>To the need below.</summary>
    Down,

    /// <summary>To the option before.</summary>
    Left,

    /// <summary>To the option after.</summary>
    Right,
}
