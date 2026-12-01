using Godot;
using WriteOff.Core.Grappling;
using WriteOff.Core.Tools;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Player;

/// <summary>
/// The grapple in the world. Each physics tick while it is out, it casts its ray, hands the hit and the use key to
/// <see cref="Grapple"/>, then throws the hooked piece's body or pulls it at the hook. The tool belt passes on reels.
/// </summary>
public partial class GrappleBeam : Node
{
    private ToolHand? _hand;
    private ShipView? _ship;
    private bool _throw;

    [Export]
    public Camera3D Camera { get; set; } = null!;

    /// <summary>The suit's body. The ray passes through it, and the tether damps against its velocity.</summary>
    [Export]
    public CharacterBody3D Suit { get; set; } = null!;

    [Export]
    public TetherLine Line { get; set; } = null!;

    /// <summary>Hands the grapple its tool hand and ship. It stays idle until this is called.</summary>
    public void Configure(ToolHand hand, ShipView ship)
    {
        _hand = hand;
        _ship = ship;
    }

    // A throw waits for the physics tick, after the grapple lets go of a part the strip bench took apart.
    public override void _UnhandledInput(InputEvent @event) =>
        _throw |= @event.IsActionPressed(ToolControls.ThrowPiece);

    public override void _PhysicsProcess(double delta)
    {
        Line.Clear();
        var thrown = _throw;
        _throw = false;
        if (_hand?.Selection.Tool != ToolKind.Grapple)
        {
            return;
        }

        var held = Input.IsActionPressed(ToolControls.UseTool) ? (float)delta : 0;
        var hit = ToolAim.Cast(Camera, _hand.Grapple.Range, Suit.GetRid());
        _hand.Grapple.Step(_ship!.Graph, ToolAim.HookOf(_ship, hit, Camera.GlobalPosition), held);
        if (thrown)
        {
            Throw(_hand.Grapple);
        }
        else if (_hand.Grapple.Tether is not null)
        {
            Pull(_hand.Grapple, _hand.Grapple.Tether);
        }
    }

    private void Pull(Grapple grapple, Tether tether)
    {
        var body = Woken(tether);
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
            Woken(tether).LinearVelocity += kick.ToGodot();
        }
    }

    // Only a free piece can be hooked, and each free piece has a rigid body of its own. A sleeping body takes no force.
    private RigidBody3D Woken(Tether tether)
    {
        var body = (RigidBody3D)_ship!.Bodies.Of(tether.Part);
        body.Sleeping = false;
        return body;
    }

    private Vector3 Forward() => -Camera.GlobalBasis.Z.Normalized();
}
