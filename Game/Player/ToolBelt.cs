using System.Linq;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Player;

public partial class ToolBelt : Node
{
    private ToolHand? _hand;
    private PanelTerms? _terms;
    private ShipView? _ship;

    [Export]
    public Camera3D Camera { get; set; } = null!;

    [Export]
    public CharacterBody3D Suit { get; set; } = null!;

    [Export]
    public GrappleBeam Beam { get; set; } = null!;

    [Export]
    public CutMark PrecisionMark { get; set; } = null!;

    [Export]
    public CutMark LanceMark { get; set; } = null!;

    public TirednessDriver Tired { get; set; } = null!;

    public StationStores Stores { get; set; } = null!;

    public ToolHand Hand => _hand!;

    public bool HasTools => _hand is not null;

    public string Readout => ToolReadout.Of(Hand, _terms!);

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
            Stores.Health.HurtByBlowout();
        }
        if (change is Severance { Ignited: true })
        {
            Stores.Health.HurtByFire();
        }
    }
}
