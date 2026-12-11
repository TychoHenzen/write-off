using Godot;
using WriteOff.Core.Shuttle;
using WriteOff.Game.Common;

namespace WriteOff.Game.Shuttle;

/// <summary>
/// The shuttle, flown from its cockpit. Out in the ring its <see cref="Thrusters"/> fly it on the player's controls,
/// except while it flies itself in to a wreck for a close pass. On its pad it stays still.
/// </summary>
public partial class ShuttleCraft : CharacterBody3D
{
    private Thrusters? _thrusters;
    private ClosePassFlight? _pass;
    private Vector3? _passPoint;
    private Vector3 _wreck;

    /// <summary>The camera in the cockpit, which shows the view while the player is aboard.</summary>
    [Export]
    public Camera3D Cockpit { get; set; } = null!;

    /// <summary>Whether the shuttle is still flying itself in to make a close pass.</summary>
    public bool Passing => _passPoint is not null;

    /// <summary>Gives the shuttle its thrusters. It stays still until it is set free in the ring.</summary>
    public void Configure(ShuttleTunables tunables)
    {
        _thrusters = new Thrusters(tunables.Flight);
        _pass = new ClosePassFlight(tunables);
    }

    public override void _Ready()
    {
        SetPhysicsProcess(false);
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
    }

    /// <summary>Starts the flight in to pass the wreck whose middle is at <paramref name="wreck"/>.</summary>
    public void FlyPass(Vector3 wreck)
    {
        _wreck = wreck;
        _passPoint = _pass!.PassPoint(GlobalPosition.ToNumerics(), wreck.ToNumerics()).ToGodot();
        Velocity = Vector3.Zero;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (IsPhysicsProcessing())
        {
            _thrusters?.Look(@event);
        }
    }

    public override void _PhysicsProcess(double delta)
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
