using Godot;
using WriteOff.Core.Grappling;
using WriteOff.Core.Tools;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Player;

/// <summary>
/// The grapple in the world: each physics tick it casts its ray, steps <see cref="Grapple"/>, then throws or pulls.
/// A tired player's hand drifts the ray and the pull, and a player who dozes off cannot let go of the key.
/// </summary>
public partial class GrappleBeam : Node
{
    private ToolHand? _hand;
    private ShipView? _ship;
    private TirednessDriver? _tired;
    private bool _throw;

    [Export]
    public Camera3D Camera { get; set; } = null!;

    /// <summary>The suit's body. The ray passes through it, and the tether damps against its velocity.</summary>
    [Export]
    public CharacterBody3D Suit { get; set; } = null!;

    [Export]
    public TetherLine Line { get; set; } = null!;

    /// <summary>Hands the grapple its tool hand, ship and tiredness. It stays idle until this is called.</summary>
    public void Configure(ToolHand hand, ShipView ship, TirednessDriver tired)
    {
        _hand = hand;
        _ship = ship;
        _tired = tired;
    }

    // A throw waits for the physics tick, after the grapple lets go of a part the strip bench took apart.
    public override void _UnhandledInput(InputEvent @event) =>
        _throw |= _tired?.ControlResponse > 0 && @event.IsActionPressed(ToolControls.ThrowPiece);

    public override void _PhysicsProcess(double delta)
    {
        Line.Clear();
        var thrown = _throw;
        _throw = false;
        if (_hand?.Selection.Tool != ToolKind.Grapple)
        {
            return;
        }

        var hit = ToolAim.Cast(_tired!.Aim(Camera), _hand.Grapple.Range, Suit.GetRid());
        var target = ToolAim.HookOf(_ship!, hit, Camera.GlobalPosition);
        if (_hand.Grapple.Step(_ship!.Graph, target, _tired.Held(delta)) is { } torn)
        {
            _ship.Apply(torn);
            SuitShove.By(torn, _ship, Suit);
        }

        if (thrown)
        {
            Throw(_hand.Grapple);
        }

        if (_hand.Grapple.Tether is not null)
        {
            Pull(_hand.Grapple, _hand.Grapple.Tether);
        }
    }

    private void Pull(Grapple grapple, Tether tether)
    {
        var body = PieceBodies.Woken(_ship!.Bodies, tether.Part);
        var hook = body.ToGlobal(tether.Anchor.ToGodot());
        var state = PieceBodies.StateOf(body);
        var ends = new TetherEnds
        {
            Hand = Camera.GlobalPosition.ToNumerics(),
            Aim = Forward().ToNumerics(),
            HandVelocity = Suit.Velocity.ToNumerics(),
            Hook = hook.ToNumerics(),
            HookVelocity = state.Motion.CarriedTo(state.Center.ToNumerics(), hook.ToNumerics()).Linear,
        };
        body.ApplyForce(grapple.Pull(ends).ToGodot(), hook - body.GlobalPosition);
        Line.Show(hook);
    }

    private void Throw(Grapple grapple)
    {
        var tether = grapple.Tether;
        var kick = grapple.Throw(Forward().ToNumerics());
        if (tether is not null)
        {
            PieceBodies.Woken(_ship!.Bodies, tether.Part).LinearVelocity += kick.ToGodot();
        }
    }

    private Vector3 Forward() => _tired!.Aim(Camera).Ahead;
}
