using System.Numerics;
using WriteOff.Core.Geometry;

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
    /// The force on the wreck, in newtons: the spring's pull along the stretch, never more than
    /// <see cref="TowTunables.MaxPull"/>. A heavier wreck feels the same force, so it speeds up and slows down slower.
    /// </summary>
    /// <param name="stretch">How far the wreck is from where the beam holds it, in metres.</param>
    public Vector3 Pull(Vector3 stretch)
    {
        return VectorLength.Clamp(stretch * tunables.Stiffness, tunables.MaxPull);
    }

    /// <summary>The heat gauge after the beam has towed for a while, where 1 is a full gauge.</summary>
    /// <param name="heat">The gauge before, from 0 when the beam is cold.</param>
    /// <param name="seconds">How long the beam towed, in seconds.</param>
    public float Heated(float heat, float seconds) => heat + (tunables.HeatRate * seconds);
}
