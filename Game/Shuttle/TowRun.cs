using WriteOff.Core.Field;
using WriteOff.Core.Shuttle;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Ring;

namespace WriteOff.Game.Shuttle;

/// <summary>
/// The shuttle's tow beam at work: which wreck it holds, how hot it is, and what each control does to the wreck. The
/// rules are <see cref="TowBeam"/>'s, and this applies their answers to the wreck's body, and to the jaws when the
/// wreck is let go in the capture zone.
/// </summary>
public sealed class TowRun(TowTunables tunables, ApproachGuide guide, FieldTunables field)
{
    private readonly TowBeam _beam = new(tunables);
    private TowState _state = TowState.Free;

    /// <summary>The wreck the beam holds, or none.</summary>
    public WreckBody? Wreck { get; private set; }

    /// <summary>The heat gauge, where 1 is full. It fills while the beam tows and empties while it is free.</summary>
    public float Heat { get; private set; }

    /// <summary>Locks the beam on the wreck that <paramref name="scanner"/> aims at, if it reaches.</summary>
    public string Lock(ShuttleScanner scanner)
    {
        var aim = scanner.Aim();
        if (aim.Wreck is not { } number)
        {
            return aim.Notice;
        }

        var wreck = scanner.Ring.Bodies[number];
        if (wreck.Strip is not null)
        {
            return field.TooBigNotice(wreck.Mass);
        }
        var step = _beam.Lock(_state, scanner.Craft.GlobalPosition.DistanceTo(wreck.Middle));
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

    /// <summary>
    /// Lets the wreck go. The jaws take it when its middle is in the capture zone and they hold nothing, and when they
    /// hold a wreck already the beam refuses the release and keeps its wreck.
    /// </summary>
    // ASSUMPTION: a wreck is in the capture zone when its middle is.
    public string Release() => Let(guide.SpotOf(Wreck));

    /// <summary>The shuttle has landed, so the beam cannot go on holding the wreck: it lets go where it is.</summary>
    public string Land() => Let(ReleaseSpot.Adrift);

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

    private string Let(ReleaseSpot spot)
    {
        var wreck = Wreck;
        var step = TowBeam.Release(_state, spot);
        _state = step.State;
        Wreck = step.State == TowState.Locked ? wreck : null;
        if (step.Docked)
        {
            guide.Take(wreck!);
        }

        return step.Notice;
    }
}
