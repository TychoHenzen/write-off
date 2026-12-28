using System.Numerics;

namespace WriteOff.Core.Ships;

/// <summary>Words a part carries, such as a room's name. <c>At</c> is in metres in the ship's frame.</summary>
public sealed record PartSign(string Text, Vector3 At, SignFacing Facing)
{
    /// <summary>
    /// The width in metres its words wrap at, as on a screen, which shows them small. Left out, they never wrap.
    /// </summary>
    public float Width { get; init; }

    /// <summary>Whether the words show only while the part is <see cref="PartCondition.Powered"/>, as a screen's do.</summary>
    public bool NeedsPower { get; init; }

    /// <summary>Whether the words show on <paramref name="part"/> now: words that need power wait for a cell.</summary>
    public bool ShownOn(Part part) => !NeedsPower || part.Powered;
}
