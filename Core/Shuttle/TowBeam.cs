using System.Numerics;

namespace WriteOff.Core.Shuttle;

/// <summary>The shuttle's tow beam. Its pulsed shots take the spin off a tumbling wreck.</summary>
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
}
