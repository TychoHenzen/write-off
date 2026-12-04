using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: with the hauler in the bay, at least three tractor beam emitters stand in it, and the player can
/// see each one.
/// </summary>
public partial class BeamEmitterSmoke : Node
{
    private const int Cluster = 3;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        await SmokeChecks.PhysicsFrames(GetTree(), 2);
        IReadOnlyList<Node3D> emitters = Bay.Beams.Emitters;
        SmokeChecks.ExpectAbove(emitters.Count, Cluster - 1, "the number of tractor beam emitters in the bay");
        foreach (var emitter in emitters)
        {
            SmokeChecks.ExpectEqual(Shows(emitter), true, $"whether the player can see emitter {emitter.Name}");
        }

        SmokeChecks.Pass(this);
    }

    // Visible, and drawn by a mesh of its own or of a node under it.
    private static bool Shows(Node3D emitter) =>
        emitter.IsVisibleInTree()
        && emitter.FindChildren("*", nameof(MeshInstance3D)).Append(emitter).OfType<MeshInstance3D>()
            .Any(mesh => mesh.Mesh is not null && mesh.IsVisibleInTree());
}
