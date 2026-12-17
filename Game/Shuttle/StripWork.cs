using WriteOff.Core.Field;
using WriteOff.Game.Ring;

namespace WriteOff.Game.Shuttle;

/// <summary>
/// The cutting of one flight: while the strip control is held with the cockpit on a wreck too big to tow and near
/// enough, the wreck's most valuable part is cut off into the net, as <see cref="FieldStrip"/> rules. The cutting beam
/// runs to the part for as long as the cut does, and the part that is cut flies from the hull into the net.
/// </summary>
public sealed class StripWork(ShuttleScanner scanner, FieldTunables field, StripGear gear)
{
    private FieldStrip? _held;

    /// <summary>Holds the strip control for <paramref name="seconds"/> more.</summary>
    public void Hold(double seconds)
    {
        if (Reached() is not { Strip: { } strip } wreck)
        {
            Let();
            return;
        }

        // A cut half made on another wreck is dropped when the shuttle turns to this one.
        if (_held != strip)
        {
            Let();
        }

        _held = strip;
        var step = strip.Hold(seconds, gear.Net);
        scanner.Cockpit.Say(step.Notice);
        Cut(wreck, step);
    }

    /// <summary>Drops a cut half made and puts the cutting beam out.</summary>
    public void Let()
    {
        _held?.Let();
        _held = null;
        gear.Rig.Rest();
    }

    // The beam runs to the part the cutter is on, and a part cut through leaves the hull for the net.
    private void Cut(WreckBody wreck, StripStep step)
    {
        if (step.Working is not { } working)
        {
            gear.Rig.Rest();
            return;
        }

        gear.Rig.Aim(WreckParts.PointOf(wreck, working));
        if (step.Cut is not null)
        {
            gear.Cargo.Take(WreckParts.Detach(wreck, working));
        }
    }

    // The wreck the shuttle aims at, when it is one to strip and near enough. Otherwise the cockpit says why not.
    private WreckBody? Reached()
    {
        var aim = scanner.Aim();
        if (aim.Wreck is not { } number)
        {
            scanner.Cockpit.Say(aim.Notice);
            return null;
        }

        var wreck = scanner.Ring.Bodies[number];
        var distance = scanner.Craft.GlobalPosition.DistanceTo(wreck.Middle);
        if (wreck.Strip is not null && distance <= field.StripReach)
        {
            return wreck;
        }

        scanner.Cockpit.Say(wreck.Strip is null ? FieldTunables.TowableNotice : field.TooFarNotice(distance));
        return null;
    }
}
