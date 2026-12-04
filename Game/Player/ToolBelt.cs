using System.Linq;
using Godot;
using WriteOff.Core.Materials;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Player;

/// <summary>
/// The suit's hand tools. Each physics tick it casts the crosshair ray and hands what it hit, and how long the use key
/// was down, to <see cref="ToolHand"/>. It marks what the cutter will cut, and shows each finished job on the ship.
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
    public CutMark PrecisionMark { get; set; } = null!;

    [Export]
    public CutMark LanceMark { get; set; } = null!;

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

    private void ShowCut(Aim? aim)
    {
        PrecisionMark.Hide();
        LanceMark.Hide();
        var mark = Hand.Selection.Mode == CutterMode.Lance ? LanceMark : PrecisionMark;
        if (Hand.Selection.MarkedJoint(Hand.Target) is { } joint)
        {
            mark.Pin(InWorld(joint.A, joint.Position));
        }

        if (aim is not null && Hand.SliceLine is { } line)
        {
            mark.Span(InWorld(aim.Part, line.From), InWorld(aim.Part, line.To));
        }
    }

    // A body's local frame is the ship's frame, so a part's body carries a point in the ship's frame into the world.
    private Vector3 InWorld(PartId part, System.Numerics.Vector3 point) =>
        _ship!.Bodies.Of(part).ToGlobal(point.ToGodot());
}
