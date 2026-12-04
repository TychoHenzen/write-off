using System.Linq;
using Godot;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: with the hauler in the bay, every tractor beam emitter shows a visible beam that reaches from the
/// emitter to the hauler's keel.
/// </summary>
public partial class BeamReachSmoke : Node
{
    // How far a beam's ends may fall short of the emitter or the keel, in metres.
    private const float Touch = 0.05f;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        await SmokeChecks.PhysicsFrames(GetTree(), 2);
        var keel = Bay.Ship.Graph.Part(Bay.Ship.Graph.Keel).Shape.Bounds();
        var local = new Aabb((keel.Center - (keel.Size / 2)).ToGodot(), keel.Size.ToGodot());
        var keelBounds = (Bay.Ship.GlobalTransform * local).Grow(Touch);
        foreach (var emitter in Bay.Beams.Emitters)
        {
            var beams = emitter.FindChildren("*", nameof(MeshInstance3D)).Append(emitter).OfType<MeshInstance3D>();
            var reaches = beams.Any(mesh => Shown(mesh) && Spans(Bounds(mesh), emitter.GlobalPosition, keelBounds));
            SmokeChecks.ExpectEqual(reaches, true, $"whether emitter {emitter.Name} shows a beam reaching the keel");
        }

        SmokeChecks.Pass(this);
    }

    private static bool Shown(MeshInstance3D mesh) => mesh.Mesh is not null && mesh.IsVisibleInTree();

    private static Aabb Bounds(MeshInstance3D mesh) => (mesh.GlobalTransform * mesh.GetAabb()).Grow(Touch);

    // A straight beam whose bounds hold the emitter and overlap the keel's bounds runs from one to the other.
    private static bool Spans(Aabb beam, Vector3 emitter, Aabb keel) =>
        beam.HasPoint(emitter) && beam.Intersects(keel);
}
