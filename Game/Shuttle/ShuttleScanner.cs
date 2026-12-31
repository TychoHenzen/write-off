using System.Linq;
using Godot;
using WriteOff.Core.Scanning;
using WriteOff.Core.Shuttle;
using WriteOff.Game.Common;
using WriteOff.Game.Ring;

namespace WriteOff.Game.Shuttle;

/// <summary>
/// The shuttle's scanner. Its controls run a long-range scan of the wreck ahead and a close pass, for which the shuttle
/// first flies itself in when the wreck is out of the pass's reach but within its approach.
/// </summary>
public partial class ShuttleScanner : Node
{
    private ScanTunables _scanner = null!;
    private ScanTarget _target = null!;

    [Export]
    public ShuttleHangar Hangar { get; set; } = null!;

    [Export]
    public ShuttleCraft Craft { get; set; } = null!;

    [Export]
    public RingField Ring { get; set; } = null!;

    [Export]
    public ShuttleHud Cockpit { get; set; } = null!;

    public override void _Ready()
    {
        _scanner = DataFiles.Load<ScanTunables>("scanning.json");
        _target = new ScanTarget(_scanner.LongRange);
        SetPhysicsProcess(false);
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed(UiActions.LongRangeScan))
        {
            LongRange();
        }

        if (@event.IsActionPressed(UiActions.ClosePass))
        {
            Pass();
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        if (Craft.Passing)
        {
            return;
        }

        SetPhysicsProcess(false);
        if (Hangar.State == ShuttleState.Flying)
        {
            Pass();
        }
    }

    private void LongRange()
    {
        var aim = Aim();
        Cockpit.Say(aim.Notice);
        if (aim.Wreck is { } number)
        {
            var wreck = Ring.Wrecks[number];
            Cockpit.ShowLongRange(LongRangeScan.Of(wreck, _scanner).Lines, Silhouette.Of(wreck, _scanner));
        }
    }

    private void Pass()
    {
        var aim = Aim();
        Cockpit.Say(aim.Notice);
        if (aim.Wreck is not { } wreck)
        {
            return;
        }

        if (_scanner.ClosePass.Reaches(Craft.GlobalPosition.ToNumerics(), Ring.Middles[wreck].ToNumerics()))
        {
            Cockpit.ShowClosePass(ClosePass.Of(Ring.Wrecks[wreck], _scanner).Lines);
            return;
        }

        Cockpit.Say(Craft.FlyPass(Ring.Middles[wreck]));
        SetPhysicsProcess(Craft.Passing);
    }

    public ScanAim Aim()
    {
        if (Hangar.State == ShuttleState.Flying && !Ring.IsBuilt)
        {
            return new ScanAim(null, "Ring registry is still being prepared. Try again shortly.");
        }

        return _target.Aim(
            Hangar.State,
            new Sight(Craft.GlobalPosition.ToNumerics(), (-Craft.GlobalBasis.Z).ToNumerics()),
            [.. Ring.Middles.Select(middle => middle.ToNumerics())]);
    }
}
