using WriteOff.Core.Shuttle;
using WriteOff.Game.Common;
using WriteOff.Game.Ring;

namespace WriteOff.Game.Shuttle;

/// <summary>
/// The shuttle's tow beam at work: which wreck it holds, how hot it is, and what each control does to the wreck. The
/// rules are <see cref="TowBeam"/>'s, and this applies their answers to the wreck's body.
/// </summary>
public sealed class TowRun(TowTunables tunables)
{
    private readonly TowBeam _beam = new(tunables);
    private TowState _state = TowState.Free;

    /// <summary>The wreck the beam holds, or none.</summary>
    public WreckBody? Wreck { get; private set; }

    /// <summary>The heat gauge, where 1 is full. It fills while the beam tows and empties while it is free.</summary>
    public float Heat { get; private set; }

    /// <summary>Locks the beam on <paramref name="wreck"/>, <paramref name="distance"/> m off, if it reaches.</summary>
    public string Lock(WreckBody wreck, float distance)
    {
        var step = _beam.Lock(_state, distance);
        Wreck = step.State == TowState.Locked ? Wreck ?? wreck : null;
        _state = step.State;
        return step.Notice;
    }

    /// <summary>Fires a pulsed shot, which takes spin off the wreck the beam holds.</summary>
    public string Fire()
    {
        var shot = _beam.Fire(_state, Wreck?.AngularVelocity.ToNumerics() ?? default);
        if (Wreck is { } wreck)
        {
            wreck.AngularVelocity = shot.Spin.ToGodot();
        }

        return shot.Notice;
    }

    /// <summary>Lets the wreck go, and the jaws take it when <paramref name="inCaptureZone"/>.</summary>
    public TowStep Release(bool inCaptureZone)
    {
        var step = TowBeam.Release(_state, inCaptureZone);
        _state = step.State;
        Wreck = null;
        return step;
    }

    /// <summary>
    /// Pulls the wreck toward the point <see cref="TowTunables.HoldDistance"/> ahead of <paramref name="craft"/>, and
    /// heats the beam for the <paramref name="delta"/> seconds it pulled.
    /// </summary>
    public void Tow(ShuttleCraft craft, double delta)
    {
        var wreck = Wreck!;
        var hold = craft.GlobalPosition - (craft.GlobalBasis.Z * tunables.HoldDistance);
        var closing = wreck.LinearVelocity - craft.Velocity;
        wreck.ApplyCentralForce(_beam.Pull((hold - wreck.Middle).ToNumerics(), closing.ToNumerics()).ToGodot());
        Heat = _beam.Heated(Heat, (float)delta);
    }

    /// <summary>Cools the beam for the <paramref name="delta"/> seconds it held nothing.</summary>
    public void Cool(double delta) => Heat = _beam.Cooled(Heat, (float)delta);
}
