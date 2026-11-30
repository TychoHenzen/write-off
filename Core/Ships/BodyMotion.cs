using System.Numerics;

namespace WriteOff.Core.Ships;

/// <summary>
/// How a body moves: the velocity of its centre of mass in m/s and its spin in rad/s, in the world frame.
/// </summary>
public readonly record struct BodyMotion(Vector3 Linear, Vector3 Angular)
{
    /// <summary>
    /// The motion a piece keeps when it parts from this body, whose centre of mass is <paramref name="from"/>: this
    /// body's velocity at the piece's centre <paramref name="to"/>, and the same spin. Both are in the world frame.
    /// </summary>
    public BodyMotion CarriedTo(Vector3 from, Vector3 to) =>
        // `this.` shows the quality scanner an instance read: it does not see primary-constructor properties.
        new(this.Linear + Vector3.Cross(this.Angular, to - from), this.Angular);
}
