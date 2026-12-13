using Godot;
using WriteOff.Core.Shuttle;
using WriteOff.Game.Common;

namespace WriteOff.Game.Shuttle;

/// <summary>
/// The shuttle, flown from its cockpit. Once launched, its <see cref="Thrusters"/> fly it on the player's controls,
/// out of the bay to the ring, except while it flies itself in to a wreck for a close pass. Parked or boarded on its
/// pad, it stays still.
/// </summary>
public partial class ShuttleCraft : CharacterBody3D
{
    private Thrusters? _thrusters;
    private ClosePassFlight? _pass;
    private ShuttleFuel? _fuel;
    private Vector3? _passPoint;
    private Vector3 _wreck;

    /// <summary>The camera in the cockpit, which shows the view while the player is aboard.</summary>
    [Export]
    public Camera3D Cockpit { get; set; } = null!;

    /// <summary>Whether the shuttle is still flying itself in to make a close pass.</summary>
    public bool Passing => _passPoint is not null;

    /// <summary>The mass of the wreck in the tow beam, in kg, or 0 with nothing in tow.</summary>
    public double TowedMass { get; set; }

    /// <summary>The reaction mass the flight has burned since the shuttle launched, in kg.</summary>
    public double FuelUsed { get; private set; }

    /// <summary>Gives the shuttle its thrusters. It stays still until it launches.</summary>
    public void Configure(ShuttleTunables tunables)
    {
        _thrusters = new Thrusters(tunables.Flight);
        _pass = new ClosePassFlight(tunables);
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
        Jump(new Transform3D(Basis.LookingAt(target - position), position));
        Velocity = Vector3.Zero;
        _passPoint = null;
        _thrusters!.Stop();
        SetPhysicsProcess(flight == ShuttleState.Flying);

        // A flight's fuel is counted from its launch, so landing keeps what the flight burned.
        if (flight == ShuttleState.Flying)
        {
            FuelUsed = 0;
        }
    }

    /// <summary>
    /// Starts the flight in to pass the wreck whose middle is at <paramref name="wreck"/>, when the wreck is near
    /// enough, and gives what the cockpit says about it.
    /// </summary>
    public string FlyPass(Vector3 wreck)
    {
        var approach = _pass!.Approach(GlobalPosition.ToNumerics(), wreck.ToNumerics());
        if (approach.PassPoint is { } passPoint)
        {
            _wreck = wreck;
            _passPoint = passPoint.ToGodot();
            Velocity = Vector3.Zero;
        }

        return approach.Notice;
    }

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
        if (_passPoint is { } passPoint)
        {
            GlobalPosition = _pass!.Step(GlobalPosition.ToNumerics(), passPoint.ToNumerics(), (float)delta).ToGodot();
            LookAt(_wreck);
            _passPoint = GlobalPosition == passPoint ? null : passPoint;
            return;
        }

        _thrusters!.Fly(this, delta);
    }

    // Jolt moves a kinematic body to a transform set on it by sweeping it there over one physics step, which flings
    // aside whatever lies on the way at thousands of metres a second. Out of the physics space the body takes the
    // new transform as it is, so the shuttle leaves the space for the move and is set down where it lands.
    private void Jump(Transform3D to)
    {
        var space = PhysicsServer3D.BodyGetSpace(GetRid());
        PhysicsServer3D.BodySetSpace(GetRid(), new Rid());
        PhysicsServer3D.BodySetState(GetRid(), PhysicsServer3D.BodyState.Transform, to);
        PhysicsServer3D.BodySetSpace(GetRid(), space);
        GlobalTransform = to;
    }
}
