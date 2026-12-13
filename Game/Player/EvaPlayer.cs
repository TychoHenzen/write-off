using Godot;
using WriteOff.Core.Eva;
using WriteOff.Game.Common;

namespace WriteOff.Game.Player;

/// <summary>
/// The player in EVA. Each physics tick its <see cref="Thrusters"/> read the controls and move the body, and the engine
/// resolves collisions.
/// </summary>
public partial class EvaPlayer : CharacterBody3D
{
    private Thrusters? _thrusters;

    /// <summary>The suit's hand tools.</summary>
    [Export]
    public ToolBelt Tools { get; set; } = null!;

    /// <summary>The player's tiredness, which a wave uses to slow the suit's controls and the tools.</summary>
    [Export]
    public TirednessDriver Tired { get; set; } = null!;

    /// <summary>Gives the player its suit. The player stays still until this is called.</summary>
    public void Configure(EvaTunables tunables)
    {
        _thrusters = new Thrusters(tunables);
        SetPhysicsProcess(true);
    }

    public override void _Ready()
    {
        SetPhysicsProcess(_thrusters is not null);
        Tools.Tired = Tired;
        Input.MouseMode = Input.MouseModeEnum.Captured;
    }

    public override void _UnhandledInput(InputEvent @event) => _thrusters?.Look(@event);

    public override void _PhysicsProcess(double delta) => _thrusters!.Fly(this, delta, Tired.ControlResponse);
}
