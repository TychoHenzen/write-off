using Godot;
using WriteOff.Core.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Bay;

/// <summary>
/// The outcrop of rock a corkboard hangs on, seen from the board: how far back from a point of the board's frame the
/// rock lies. <paramref name="Board"/> is the board's place in the bay's frame, the frame the rock's data is in. The
/// board faces +Z, so its back is -Z.
/// </summary>
public sealed record BoardWall(RockSurface Rock, Transform3D Board)
{
    /// <summary>
    /// The distance in metres from <paramref name="at"/>, a point in the board's frame, straight back to the rock, or
    /// null when no rock lies behind that point.
    /// </summary>
    public float? Gap(Vector3 at) =>
        Rock.Reach((Board * at).ToNumerics(), (-Board.Basis.Z.Normalized()).ToNumerics());
}
