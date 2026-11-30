using System.Numerics;

namespace WriteOff.Core.Ships;

/// <summary>
/// How a body moves: the velocity of its centre of mass in m/s and its spin in rad/s, in the world frame.
/// </summary>
public readonly record struct BodyMotion(Vector3 Linear, Vector3 Angular)
{
    /// <summary>
    /// The motion a piece keeps when it parts from this body: the velocity this body had at the piece's centre of mass,
    /// and the same spin. Nothing pushes the piece, so it drifts and spins on exactly as it was moving.
    /// </summary>
    /// <param name="from">This body's centre of mass, in the world frame.</param>
    /// <param name="to">The piece's centre of mass, in the world frame.</param>
    // `this.` shows the quality scanner an instance read: it does not see primary-constructor properties.
    public BodyMotion CarriedTo(Vector3 from, Vector3 to) =>
        new(this.Linear + Vector3.Cross(this.Angular, to - from), this.Angular);
}
