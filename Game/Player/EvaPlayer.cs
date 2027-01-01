using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Eva;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Player;

/// <summary>
/// The player in EVA. Each physics tick its <see cref="Thrusters"/> read the controls and move the body, and the engine
/// resolves collisions.
/// </summary>
public partial class EvaPlayer : CharacterBody3D
{
    private Thrusters? _thrusters;
    private readonly HashSet<RigidBody3D> _touchingPieces = [];

    /// <summary>The suit's hand tools.</summary>
    [Export]
    public ToolBelt Tools { get; set; } = null!;

    /// <summary>The player's tiredness, which a wave uses to slow the suit's controls and the tools.</summary>
    [Export]
    public TirednessDriver Tired { get; set; } = null!;

    [Export]
    public StationStores Stores { get; set; } = null!;

    [Export]
    public Area3D ImpactSensor { get; set; } = null!;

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
        Tools.Stores = Stores;
        Input.MouseMode = MouseLook.Held;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (InputOwnership.SuppressReleaseMouse && @event.IsActionPressed(UiActions.ReleaseMouse))
        {
            return;
        }

        _thrusters?.Look(@event);
    }

    public override void _PhysicsProcess(double delta)
    {
        _thrusters!.Fly(this, delta, Tired.ControlResponse);
        HitLoosePieces();
    }

    private void HitLoosePieces()
    {
        var touching = ImpactSensor.GetOverlappingBodies().OfType<RigidBody3D>()
            .Where(piece => Stores.Bay.Ship.Bodies.Free.All.Contains(piece)).ToHashSet();
        foreach (var piece in touching.Except(_touchingPieces))
        {
            var contactOffset = ImpactSensor.GlobalPosition - piece.GlobalTransform * piece.CenterOfMass;
            var motion = piece.LinearVelocity + piece.AngularVelocity.Cross(contactOffset);
            var healthBefore = Stores.Today.Stored.Health;
            Stores.Health.HitByPiece(piece.Mass, (motion - Velocity).Length());
            Stores.Hud.Impact.ShowDamage(healthBefore - Stores.Today.Stored.Health);
        }
        _touchingPieces.Clear();
        _touchingPieces.UnionWith(touching);
    }
}
