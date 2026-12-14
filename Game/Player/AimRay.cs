using Godot;

namespace WriteOff.Game.Player;

/// <summary>
/// The way the player's hand points: straight ahead of <paramref name="Camera"/>, turned by how far a heavy
/// tiredness wave has drifted the hand, as yaw in x and pitch in y, in radians.
/// </summary>
public readonly record struct AimRay(Camera3D Camera, System.Numerics.Vector2 Drift)
{
    /// <summary>The unit direction the hand points in, in world space.</summary>
    public Vector3 Ahead
    {
        get
        {
            var basis = Camera.GlobalBasis;
            var turn = new Basis(basis.Y.Normalized(), Drift.X) * new Basis(basis.X.Normalized(), Drift.Y);
            return turn * -basis.Z.Normalized();
        }
    }
}
