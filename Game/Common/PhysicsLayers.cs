namespace WriteOff.Game.Common;

/// <summary>
/// The physics layers bodies sit on, as bit masks. A moving body bumps into a fixed one only when the moving body's
/// mask holds the fixed body's layer, so a fixed body's own mask does not matter.
/// </summary>
public static class PhysicsLayers
{
    /// <summary>Everything solid: the ship and its pieces, the asteroid's rock and the suit.</summary>
    public const uint Solid = 1;

    /// <summary>
    /// The invisible fence that keeps loose pieces in the bay. Only pieces bump into it: the suit flies through, and
    /// the tools' rays pass through.
    /// </summary>
    public const uint Fence = 2;

    /// <summary>
    /// The ring's grains of rock and ice. Only a wreck in tow bumps into them: the shuttle flies through, as it did
    /// before the grains had any body.
    /// </summary>
    public const uint Grain = 4;
}
