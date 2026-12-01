using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Physics;
using WriteOff.Core.Ships;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Stress;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of the physics budget: each ring of the broken hauler is one welded body, idle pieces sleep, and
/// under a cap of one only the piece a drop point draws in stays awake, though it is the furthest from the player.
/// </summary>
public partial class PhysicsBudgetSmoke : Node
{
    // Jolt puts a body to sleep after half a second at rest.
    private const int SleepFrames = 60;

    // 4 rings, 24 plates halved into 48, and 6 components.
    private const int Pieces = 58;

    private static readonly string[] RingSides = ["floor", "port", "starboard", "roof"];
    private static readonly PartId Caught = new("panel-port-1a");

    // In the ship's frame: past the bow, so the ferrous bin is the furthest from the player of any piece.
    private static readonly Vector3 BowEnd = new(0, 0, 16);

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var cap = DataFiles.Load<PhysicsTunables>("physics.json").ActiveBodyCap;
        SmokeChecks.ExpectEqual(Bay.Budget.InForce.Cap, cap, "the bay's cap on awake pieces");
        Breakup.Unbolt(Bay.Ship);
        Breakup.HalvePlates(Bay.Ship);
        await SmokeChecks.PhysicsFrames(GetTree(), SleepFrames);

        var pieces = Bay.Ship.Bodies.Free.All.ToList();
        SmokeChecks.ExpectEqual(pieces.Count, Pieces, "the free pieces");
        SmokeChecks.ExpectEqual(pieces.Count(body => body.Sleeping), Pieces, "the free pieces asleep");
        SmokeChecks.ExpectEqual(Bay.Ship.Bodies.Free.Awake.Count, 0, "the free pieces the budget counts awake");
        Array.ForEach([1, 2, 3, 4], ExpectWelded);
        await ExpectCapped(pieces);
        SmokeChecks.Pass(this);
    }

    // The drop point's field takes a frame to see the piece put in it, so the cap comes in two frames later.
    private async Task ExpectCapped(List<RigidBody3D> pieces)
    {
        Bay.Player.GlobalPosition = Bay.Ship.ToGlobal(BowEnd);
        pieces.ForEach(Kick);
        var caught = DropSmoke.Place(Bay, Caught, DropSmoke.Center(Bay, "ferrous_bin"));
        await SmokeChecks.PhysicsFrames(GetTree(), 2);
        Bay.Budget.Configure(new ActiveBodyBudget(new PhysicsTunables { ActiveBodyCap = 1 }));
        await SmokeChecks.PhysicsFrames(GetTree(), 2);

        var awake = pieces.Where(body => !body.Sleeping).ToList();
        SmokeChecks.ExpectEqual(awake.Count, 1, "the pieces awake under a cap of one");
        SmokeChecks.ExpectEqual(awake[0], caught, "the piece awake");
        SmokeChecks.ExpectEqual(Bay.Ship.Bodies.Free.Awake.Single(), caught, "the piece the budget counts awake");
        var drifting = pieces.Count(body => body.Sleeping && body.LinearVelocity != Vector3.Zero);
        SmokeChecks.ExpectEqual(drifting, 0, "the pieces put to sleep that still move");
    }

    private void Kick(RigidBody3D body)
    {
        Bay.Ship.Bodies.Free.Wake(body);
        body.LinearVelocity = Vector3.Up;
    }

    // The ring's four frames share one body, which carries the mass of all four.
    private void ExpectWelded(int ring)
    {
        var parts = RingSides.Select(side => new PartId($"ring{ring}-{side}")).ToList();
        var bodies = parts.Select(Bay.Ship.Bodies.Of).Distinct().ToList();
        SmokeChecks.ExpectEqual(bodies.Count, 1, $"the bodies carrying ring {ring}");
        var mass = parts.Sum(part => Bay.Ship.Graph.Part(part).Mass);
        var body = (RigidBody3D)bodies[0];
        SmokeChecks.ExpectBelow(Mathf.Abs(body.Mass - (float)mass), 0.01f, $"how far ring {ring}'s mass is off");
    }
}
