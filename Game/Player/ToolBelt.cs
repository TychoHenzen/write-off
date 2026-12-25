using System.Linq;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.Game.Bay;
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
    private PanelTerms? _terms;
    private ShipView? _ship;

    [Export]
    public Camera3D Camera { get; set; } = null!;

    /// <summary>The suit's body, which the crosshair ray passes through, and which a blowout can shove.</summary>
    [Export]
    public CharacterBody3D Suit { get; set; } = null!;

    [Export]
    public GrappleBeam Beam { get; set; } = null!;

    [Export]
    public CutMark PrecisionMark { get; set; } = null!;

    [Export]
    public CutMark LanceMark { get; set; } = null!;

    /// <summary>The player's tiredness, which lets go of the tool and drifts the hand off the crosshair.</summary>
    public TirednessDriver Tired { get; set; } = null!;

    public StationStores Stores { get; set; } = null!;

    /// <summary>The tool state. Set by <see cref="Configure"/>.</summary>
    public ToolHand Hand => _hand!;

    /// <summary>Whether the suit has its tools yet, which it does once a ship is docked.</summary>
    public bool HasTools => _hand is not null;

    /// <summary>The tool panel's text.</summary>
    public string Readout => ToolReadout.Of(Hand, _terms!);

    /// <summary>Gives the suit its tools. They stay idle until this is called.</summary>
    public void Configure(ToolHand hand, PanelTerms terms, ShipView ship)
    {
        _hand = hand;
        _terms = terms;
        _ship = ship;
        Beam.Configure(hand, ship, Tired);
        SetPhysicsProcess(true);
    }

    public override void _Ready() => SetPhysicsProcess(_hand is not null);

    public override void _UnhandledInput(InputEvent @event)
    {
        var action = ToolControls.Presses.FirstOrDefault(name => @event.IsActionPressed(name));
        // A dozing player has no control, so the tool in their hand stays the one they were holding.
        if (action is not null && Tired.ControlResponse > 0)
        {
            _hand?.Press(action);
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        var cast = ToolAim.Cast(Tired.Aim(Camera), Hand.Reach, Suit.GetRid());
        var aim = ToolAim.Of(_ship!, cast, Camera.GlobalBasis.X);
        var change = Hand.Step(_ship!.Graph, aim, Tired.Held(delta));
        ShowCut();
        if (change is not null)
        {
            _ship.Apply(change);
            SuitShove.By(change, _ship, Suit);
            Injure(change);
        }
    }

    // Each cutter mode has its own mark, so only the mark of the mode in hand shows.
    private void ShowCut()
    {
        var lance = Hand.Selection.Mode == CutterMode.Lance;
        (lance ? PrecisionMark : LanceMark).Hide();
        (lance ? LanceMark : PrecisionMark).Track(Hand, _ship!);
    }

    private void Injure(ShipChange change)
    {
        if (change is Severance { BlewOut: true } blowout
            && Blowout.Shove(blowout, _ship!.ToLocal(Suit.GlobalPosition).ToNumerics(), _ship.Hazards)
                != System.Numerics.Vector3.Zero)
        {
            Stores.HurtByBlowout();
        }
        if (change is Severance { Ignited: true })
        {
            Stores.HurtByFire();
        }
    }
}
