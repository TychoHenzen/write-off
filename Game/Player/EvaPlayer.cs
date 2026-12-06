using Godot;
using WriteOff.Core.Eva;
using WriteOff.Game.Common;

namespace WriteOff.Game.Player;

/// <summary>
/// The player in EVA. Each physics tick it reads the controls, asks <see cref="EvaSuit"/> for the new orientation and
/// velocity, and lets the engine move the body and resolve collisions.
/// </summary>
public partial class EvaPlayer : CharacterBody3D
{
    private EvaSuit? _suit;
    private Vector2 _look;
    private float _rollRate;

    /// <summary>The suit's hand tools.</summary>
    [Export]
    public ToolBelt Tools { get; set; } = null!;

    /// <summary>Gives the player its suit. The player stays still until this is called.</summary>
    public void Configure(EvaTunables tunables)
    {
        _suit = new EvaSuit(tunables);
        SetPhysicsProcess(true);
    }

    public override void _Ready()
    {
        SetPhysicsProcess(_suit is not null);
        Input.MouseMode = Input.MouseModeEnum.Captured;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed(UiActions.ReleaseMouse))
        {
            Input.MouseMode = Input.MouseModeEnum.Visible;
            return;
        }

        if (@event is InputEventMouseButton { Pressed: true })
        {
            Input.MouseMode = Input.MouseModeEnum.Captured;
        }

        _look += Input.MouseMode == Input.MouseModeEnum.Captured ? MouseTravel(@event) : Vector2.Zero;
    }

    public override void _PhysicsProcess(double delta)
    {
        var input = EvaControls.Read(action => Input.GetActionStrength(action), _look.ToNumerics());
        _look = Vector2.Zero;
        var before = new EvaPose(Quaternion.ToNumerics(), Velocity.ToNumerics()) { RollRate = _rollRate };
        var pose = _suit!.Step(before, input, (float)delta);
        Quaternion = pose.Orientation.ToGodot();
        Velocity = pose.Velocity.ToGodot();
        _rollRate = pose.RollRate;
        MoveAndSlide();
    }

    private static Vector2 MouseTravel(InputEvent @event) =>
        @event is InputEventMouseMotion motion ? motion.ScreenRelative : Vector2.Zero;
}
