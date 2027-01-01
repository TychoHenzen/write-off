using System;
using Godot;
using WriteOff.Core.Shuttle;
using WriteOff.Game.Common;
using WriteOff.Game.Player;

namespace WriteOff.Game.Shuttle;

/// <summary>
/// The shuttle, flown from its cockpit. Once launched, its <see cref="Thrusters"/> fly it on the player's controls,
/// out of the bay to the ring, except while it flies itself in to a wreck for a close pass. Parked or boarded on its
/// pad, it stays still.
/// </summary>
public partial class ShuttleCraft : CharacterBody3D
{
    private Thrusters? _thrusters;
    private PassPilot? _pilot;
    private ShuttleFuel? _fuel;

    /// <summary>The camera in the cockpit, which shows the view while the player is aboard.</summary>
    [Export]
    public Camera3D Cockpit { get; set; } = null!;

    /// <summary>The player's tiredness, whose waves slow the shuttle's thrust and look.</summary>
    [Export]
    public TirednessDriver Tired { get; set; } = null!;

    /// <summary>Whether the shuttle is still flying itself in to make a close pass.</summary>
    public bool Passing => _pilot is { Active: true };

    /// <summary>The mass of the wreck in the tow beam, in kg, or 0 with nothing in tow.</summary>
    public double TowedMass { get; set; }

    /// <summary>The reaction mass the flight has burned since the shuttle launched, in kg.</summary>
    public double FuelUsed { get; private set; }

    /// <summary>Gives the shuttle its thrusters. It stays still until it launches.</summary>
    public void Configure(ShuttleTunables tunables, Func<Vector3, Vector3, double, Vector3>? travelLimit = null)
    {
        _thrusters = new Thrusters(tunables.Flight, travelLimit);
        _pilot = new PassPilot(new ClosePassFlight(tunables));
        _fuel = new ShuttleFuel(tunables);
    }

    public override void _Ready()
    {
        SetPhysicsProcess(false);
        SetProcessUnhandledInput(false);
        Cockpit.SetCullMaskValue(RenderLayers.StructureOverlay, false);
        Cockpit.SetCullMaskValue(RenderLayers.MaterialOverlay, false);
    }

    /// <summary>
    /// Sets the shuttle down still at <paramref name="position"/>, facing <paramref name="target"/>, and lets the
    /// player fly it from there when <paramref name="flight"/> says so.
    /// </summary>
    public void Place(Vector3 position, Vector3 target, ShuttleState flight)
    {
        // A look straight up or down has no horizon to keep level, so the shuttle then takes forward as its up.
        var look = target - position;
        var up = look.Normalized().Cross(Vector3.Up).IsZeroApprox() ? Vector3.Forward : Vector3.Up;
        Teleport.Body(this, new Transform3D(Basis.LookingAt(look, up), position));
        Velocity = Vector3.Zero;
        _pilot!.Cancel();
        _thrusters!.Stop();
        var flying = flight == ShuttleState.Flying;
        SetPhysicsProcess(flying);

        // A flight's fuel is counted from its launch, so landing keeps what the flight burned.
        FuelUsed = flying ? 0 : FuelUsed;
    }

    /// <summary>
    /// Starts the flight in to pass the wreck whose middle is at <paramref name="wreck"/>, when the wreck is near
    /// enough, and gives what the cockpit says about it.
    /// </summary>
    public string FlyPass(Vector3 wreck) => _pilot!.Start(this, wreck);

    // The seat turns this on while the player is aboard, so the release control frees the mouse on the pad too. The
    // look gathered on the pad is forgotten when the shuttle launches.
    public override void _UnhandledInput(InputEvent @event) => _thrusters?.Look(@event);

    public override void _PhysicsProcess(double delta)
    {
        var from = GlobalPosition;
        Move(delta);
        FuelUsed += _fuel!.Burn(from.DistanceTo(GlobalPosition), (float)TowedMass);
    }

    private void Move(double delta)
    {
        if (Passing)
        {
            _pilot!.Fly(this, delta);
            return;
        }

        _thrusters!.Fly(this, delta, Tired.ControlResponse);
    }
}
