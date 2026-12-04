using System.Linq;
using Godot;
using WriteOff.Core.Materials;
using WriteOff.Core.Tools;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Player;

/// <summary>
/// The suit's hand tools. Each physics tick it casts the crosshair ray and hands what it hit, and how long the use key
/// was down, to <see cref="ToolHand"/>. It marks where a slice would run and shows a finished job's change on the ship.
/// </summary>
public partial class ToolBelt : Node
{
    private ToolHand? _hand;
    private GradeScale? _grades;
    private ShipView? _ship;

    [Export]
    public Camera3D Camera { get; set; } = null!;

    /// <summary>The suit's body, which the crosshair ray passes through.</summary>
    [Export]
    public CollisionObject3D Suit { get; set; } = null!;

    [Export]
    public GrappleBeam Beam { get; set; } = null!;

    [Export]
    public CutMark Mark { get; set; } = null!;

    /// <summary>The tool state. Set by <see cref="Configure"/>.</summary>
    public ToolHand Hand => _hand!;

    /// <summary>The tool panel's text.</summary>
    public string Readout => ToolReadout.Of(Hand, _grades!);

    /// <summary>Gives the suit its tools. They stay idle until this is called.</summary>
    public void Configure(ToolHand hand, GradeScale grades, ShipView ship)
    {
        _hand = hand;
        _grades = grades;
        _ship = ship;
        Beam.Configure(hand, ship);
        SetPhysicsProcess(true);
    }

    public override void _Ready() => SetPhysicsProcess(_hand is not null);

    public override void _UnhandledInput(InputEvent @event)
    {
        var action = ToolControls.Presses.FirstOrDefault(name => @event.IsActionPressed(name));
        if (action is not null)
        {
            _hand?.Press(action);
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        var held = Input.IsActionPressed(ToolControls.UseTool) ? (float)delta : 0;
        var aim = ToolAim.Of(_ship!, ToolAim.Cast(Camera, Hand.Reach, Suit.GetRid()), Camera.GlobalBasis.X);
        var change = Hand.Step(_ship!.Graph, aim, held);
        ShowCut(aim);
        if (change is not null)
        {
            _ship.Apply(change);
        }
    }

    // A body's local frame is the ship's frame, so the aimed part's body carries the line into the world.
    private void ShowCut(Aim? aim)
    {
        if (aim is null || Hand.SliceLine is not { } line)
        {
            Mark.Hide();
            return;
        }

        var body = _ship!.Bodies.Of(aim.Part);
        Mark.Span(body.ToGlobal(line.From.ToGodot()), body.ToGlobal(line.To.ToGodot()));
    }
}
