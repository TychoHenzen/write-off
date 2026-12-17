using WriteOff.Core.Field;
using WriteOff.Game.Ring;

namespace WriteOff.Game.Shuttle;

/// <summary>
/// The cutting of one flight: while the strip control is held with the cockpit on a wreck too big to tow and near
/// enough, the wreck's most valuable part is cut off into <paramref name="net"/>, as <see cref="FieldStrip"/> rules.
/// </summary>
public sealed class StripWork(ShuttleScanner scanner, FieldTunables field, CargoNet net)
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
        var step = strip.Hold(seconds, net);
        scanner.Cockpit.Say(step.Notice);
        if (step.Cut is { } part)
        {
            wreck.Cut(part.Id);
        }
    }

    /// <summary>Drops a cut half made.</summary>
    public void Let()
    {
        _held?.Let();
        _held = null;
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
