using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Physics;
using WriteOff.Game.Player;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Bay;

/// <summary>
/// Holds the bay to its budget of awake free pieces. Each physics frame, once the grapple and the drop points have
/// woken the pieces they work on, it puts every awake piece past the cap to sleep, and so stops it where it is.
/// </summary>
public partial class PieceBudget : Node
{
    private ActiveBodyBudget? _budget;

    [Export]
    public ShipView Ship { get; set; } = null!;

    [Export]
    public EvaPlayer Player { get; set; } = null!;

    [Export]
    public DropPoints Drops { get; set; } = null!;

    /// <summary>The budget in force. Set by <see cref="Configure"/>.</summary>
    public ActiveBodyBudget InForce => _budget!;

    /// <summary>Puts <paramref name="budget"/> in force from the next physics frame.</summary>
    public void Configure(ActiveBodyBudget budget)
    {
        _budget = budget;
        SetPhysicsProcess(true);
    }

    public override void _Ready()
    {
        // After the grapple and the drop points.
        ProcessPhysicsPriority = 2;
        SetPhysicsProcess(_budget is not null);
    }

    public override void _PhysicsProcess(double delta)
    {
        var awake = Ship.Bodies.Pieces().Where(body => !body.Sleeping).ToList();
        if (awake.Count <= InForce.Cap)
        {
            return;
        }

        var inUse = InUse();
        foreach (var body in InForce.OverCap(awake, body => Claim(body, inUse)))
        {
            Stop(body);
        }
    }

    // Jolt stops a body it puts to sleep, but the node would go on reporting the old velocity, which a cut would carry
    // to the halves.
    private static void Stop(RigidBody3D body)
    {
        body.LinearVelocity = Vector3.Zero;
        body.AngularVelocity = Vector3.Zero;
        body.Sleeping = true;
    }

    private BodyClaim Claim(RigidBody3D body, HashSet<RigidBody3D> inUse) =>
        new(PieceBodies.CenterOf(body).DistanceTo(Player.GlobalPosition), inUse.Contains(body));

    // Each piece a drop point is drawing in, and the piece the grapple holds.
    private HashSet<RigidBody3D> InUse()
    {
        var inUse = Drops.Caught().ToHashSet();
        var tether = Player.Tools.Hand.Grapple.Tether;
        if (tether is not null && Ship.Bodies.Of(tether.Part) is RigidBody3D held)
        {
            inUse.Add(held);
        }

        return inUse;
    }
}
