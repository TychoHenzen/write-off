using WriteOff.Core.Feedback;

namespace WriteOff.Core.Story;

/// <summary>
/// The ship a pin was found on. <paramref name="Origin"/> tells ships apart, such as "seed 42" or the name of a
/// hand-built one, so two ships with the same nameplate still get a group each, and <paramref name="Name"/> is the
/// nameplate the group is titled with.
/// </summary>
public readonly record struct PinShip(string Origin, string Name)
{
    /// <summary>The ship <paramref name="docked"/> in the jaws, a generated hauler by seed, any other by name.</summary>
    public static PinShip Of(DockedShip docked) =>
        new(docked.Seed is { } seed ? $"seed {seed}" : $"ship {docked.Name}", docked.Name);
}
