using Godot;
using WriteOff.Core.Field;
using WriteOff.Core.Shuttle;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Shuttle;

/// <summary>
/// The shuttle's tractor beam. Its controls lock the beam on the wreck ahead, fire a pulsed shot that slows the wreck's
/// spin, and release the wreck, which the jaws take when it is in the capture zone. While the beam holds a wreck it
/// pulls it along, heats up, draws a line to it and shows the wreck's spin and value on the cockpit's tow readout.
/// </summary>
public partial class ShuttleTow : Node
{
    private TowRun _run = null!;

    /// <summary>The scanner, which picks the wreck ahead and reaches the shuttle, the ring and the cockpit.</summary>
    [Export]
    public ShuttleScanner Scanner { get; set; } = null!;

    /// <summary>The approach to the jaws, where a wreck let go is taken into the bay.</summary>
    [Export]
    public ApproachGuide Guide { get; set; } = null!;

    [Export]
    public TowReadout Readout { get; set; } = null!;

    [Export]
    public TowLine Line { get; set; } = null!;

    public override void _Ready()
    {
        _run = new TowRun(
            DataFiles.Load<TowTunables>("towing.json"),
            Guide,
            DataFiles.Load<FieldTunables>("field.json"));
        SetPhysicsProcess(false);

        // The pulse shares the left mouse button with the suit's tools, so the seat hands the controls over aboard.
        SetProcessUnhandledInput(false);
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed(UiActions.TowLock))
        {
            Follow(_run.Lock(Scanner));
        }

        if (@event.IsActionPressed(UiActions.TowPulse))
        {
            Follow(_run.Fire());
        }

        if (@event.IsActionPressed(UiActions.TowRelease))
        {
            Follow(_run.Release());
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_run.Wreck is null)
        {
            _run.Cool(delta);
            SetPhysicsProcess(_run.Heat > 0);
            return;
        }

        if (Scanner.Hangar.State != ShuttleState.Flying)
        {
            Follow(_run.Land());
            return;
        }

        var wreck = _run.Wreck!;
        _run.Tow(Scanner.Craft, delta);
        Readout.Update(_run.Heat, TowReading.Lines(wreck.AngularVelocity.Length(), wreck.Damage));
        Line.Reach(wreck.Middle);
    }

    // The notice goes up, and the beam's visible parts and the shuttle's towed mass follow what the beam holds now. The
    // beam keeps running while it holds a wreck or has heat to shed.
    private void Follow(string notice)
    {
        Scanner.Cockpit.Say(notice);
        var held = _run.Wreck;
        SetPhysicsProcess(held is not null || _run.Heat > 0);
        Scanner.Craft.TowedMass = held?.Mass ?? 0;
        Readout.Visible = held is not null;
        Line.Visible = held is not null;
    }
}
