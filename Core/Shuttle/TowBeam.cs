using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Readouts;

namespace WriteOff.Core.Shuttle;

/// <summary>
/// The shuttle's tow beam: a spring tether with a maximum pull. Its pulsed shots take the spin off a tumbling wreck.
/// </summary>
public sealed class TowBeam(TowTunables tunables)
{
    /// <summary>
    /// The wreck's spin after one pulsed shot: the same axis with <see cref="TowTunables.PulseDespin"/> less of it,
    /// and none once the shot takes all that is left.
    /// </summary>
    /// <param name="spin">The wreck's spin before the shot, in rad/s about each axis.</param>
    public Vector3 Pulse(Vector3 spin)
    {
        var rate = spin.Length();
        return rate <= tunables.PulseDespin ? Vector3.Zero : spin * ((rate - tunables.PulseDespin) / rate);
    }

    /// <summary>
    /// The force on the wreck, in newtons: the spring's pull along the stretch less the drag of the wreck's motion,
    /// never past <see cref="TowTunables.MaxPull"/>. A heavier wreck feels the same force, so it is slower to move.
    /// </summary>
    /// <param name="stretch">How far the wreck is from where the beam holds it, in metres.</param>
    /// <param name="closing">How fast the wreck moves against the shuttle, in m/s. Left out, it keeps pace.</param>
    public Vector3 Pull(Vector3 stretch, Vector3 closing = default) =>
        VectorLength.Clamp((stretch * tunables.Stiffness) - (closing * tunables.Damping), tunables.MaxPull);

    /// <summary>
    /// The heat gauge after the beam has towed for a while, where 1 is a full gauge, which the gauge does not pass.
    /// </summary>
    /// <param name="heat">The gauge before, from 0 when the beam is cold.</param>
    /// <param name="seconds">How long the beam towed, in seconds.</param>
    public float Heated(float heat, float seconds) => MathF.Min(1, heat + (tunables.HeatRate * seconds));

    /// <summary>The heat gauge after the beam held no wreck for a while, where it stops at 0.</summary>
    /// <param name="heat">The gauge before, where 1 is full.</param>
    /// <param name="seconds">How long the beam held nothing, in seconds.</param>
    // ASSUMPTION: no owner number sets the cooling, so cool_rate is twice heat_rate.
    public float Cooled(float heat, float seconds) => MathF.Max(0, heat - (tunables.CoolRate * seconds));

    /// <summary>The lock control: a free beam locks on the wreck ahead when it is within reach.</summary>
    /// <param name="state">Whether the beam holds a wreck now.</param>
    /// <param name="distance">How far the wreck ahead is from the shuttle, in metres.</param>
    public TowStep Lock(TowState state, float distance) => state switch
    {
        TowState.Locked => new(state, "The beam is already locked"),
        _ when distance <= tunables.LockReach => new(TowState.Locked, "Beam locked on the wreck ahead"),
        _ => new(
            state,
            Wording.Invariant($"The wreck is {distance:0} m away. Lock from within {tunables.LockReach:0} m")),
    };

    /// <summary>
    /// The release control: a locked beam lets the wreck go, and the jaws take it when it is in the capture zone and
    /// they hold nothing. Full jaws refuse the release, so the beam keeps the wreck.
    /// </summary>
    /// <param name="state">Whether the beam holds a wreck now.</param>
    /// <param name="spot">Where the wreck is, and whether the jaws have room for it.</param>
    public static TowStep Release(TowState state, ReleaseSpot spot = ReleaseSpot.Adrift) => (state, spot) switch
    {
        (TowState.Locked, ReleaseSpot.JawsEmpty) => new(TowState.Free, "The jaws hold the wreck", Docked: true),
        (TowState.Locked, ReleaseSpot.JawsFull) => new(TowState.Locked, "The jaws are full"),
        (TowState.Locked, _) => new(TowState.Free, "Beam released"),
        _ => new(state, "The beam is not locked"),
    };

    /// <summary>The fire control: a locked beam fires a pulsed shot, which takes spin off the wreck.</summary>
    /// <param name="state">Whether the beam holds a wreck now.</param>
    /// <param name="spin">The wreck's spin before the shot, in rad/s about each axis.</param>
    public TowShot Fire(TowState state, Vector3 spin)
    {
        if (state != TowState.Locked)
        {
            return new TowShot(spin, "Lock the beam on a wreck before you fire");
        }

        var left = Pulse(spin);
        return new TowShot(
            left,
            spin == Vector3.Zero
                ? "The wreck is not spinning"
                : Wording.Invariant($"Pulse fired. The wreck spins at {left.Length():0.00} rad/s"));
    }
}
