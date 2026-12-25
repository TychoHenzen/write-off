using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>
/// Checks that the corkboard hangs on the outcrop behind the workshop bench: it has its brackets, and the real rock,
/// the one the player's suit bumps into, stands where each bracket's foot is.
/// </summary>
public static class BoardBracketChecks
{
    private const int Brackets = 4;
    private const float Tolerance = 0.1f;
    private const float PastTheFoot = 1f;
    private const int CollisionFrames = 30;

    /// <summary>Fails unless every bracket of the board ends on the crater's collision, within 0.1 m.</summary>
    public static async Task HangOnTheRock(BreakingBay bay)
    {
        await SmokeChecks.PhysicsFrames(bay.GetTree(), CollisionFrames);
        var hang = bay.GetNode("CorkBoard").GetNode("Hang");
        var brackets = hang.GetChildren().OfType<Node3D>().Where(node => node.Name.ToString().StartsWith("Bracket"))
            .ToList();
        SmokeChecks.ExpectEqual(brackets.Count, Brackets, "the brackets the board hangs on");
        foreach (var bracket in brackets)
        {
            ExpectRockAtTheFoot(bay, bracket);
        }
    }

    private static void ExpectRockAtTheFoot(BreakingBay bay, Node3D bracket)
    {
        var length = ((BoxMesh)bracket.GetNode<MeshInstance3D>("Arm").Mesh).Size.Z;
        var from = bracket.GlobalPosition;
        var back = -bracket.GlobalTransform.Basis.Z.Normalized();
        var query = PhysicsRayQueryParameters3D.Create(from, from + (back * (length + PastTheFoot)));
        var hit = bay.GetWorld3D().DirectSpaceState.IntersectRay(query);
        SmokeChecks.ExpectEqual(hit.Count > 0, true, $"the rock behind {bracket.Name}");
        var off = MathF.Abs(from.DistanceTo((Vector3)hit["position"]) - (length - BoardBrackets.Sink));
        SmokeChecks.ExpectBelow(off, Tolerance, $"how far {bracket.Name}'s foot is off the rock");
    }
}
