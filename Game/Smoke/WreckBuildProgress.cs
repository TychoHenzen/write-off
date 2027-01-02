using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Game.Ring;

namespace WriteOff.Game.Smoke;

/// <summary>Progressive batches replace exactly the source geometry already built, without a visible gap.</summary>
internal static class WreckBuildProgress
{
    internal static async Task ExpectSection(SceneTree tree, RingField ring, WreckBody partial)
    {
        while (ring.IsBuilding && !ring.Bodies.Contains(partial))
        {
            if (CheckProgress(partial))
            {
                return;
            }

            await tree.ToSignal(tree, SceneTree.SignalName.ProcessFrame);
        }

        throw new System.InvalidOperationException("No visible completed section was observed before ring readiness.");
    }

    private static bool CheckProgress(WreckBody partial)
    {
        var chunks = partial.RenderBatches.Chunks.ToList();
        var parts = chunks.Sum(chunk => chunk.Parts.Count);
        var unbatched = partial.GetChildren().OfType<MeshInstance3D>().Count(VisibleSource);
        var shapes = partial.GetChildren().OfType<CollisionShape3D>().Count();
        SmokeChecks.ExpectBelow(unbatched, WreckMeshBatches.PartsPerChunk + 1,
            "at most one unfinished section draws source meshes");
        SmokeChecks.ExpectEqual(parts + unbatched, shapes,
            "every built shape has visible source or batch geometry");
        if (parts == 0)
        {
            return false;
        }

        SmokeChecks.ExpectEqual(chunks.All(chunk => chunk.Root.IsVisibleInTree()), true,
            "complete batches are visible");
        SmokeChecks.ExpectEqual(chunks.SelectMany(chunk => chunk.Parts)
            .All(part => part.Hull.Mesh is null && part.Paint.Mesh is null), true,
            "the visible batches no longer duplicate their source meshes");
        GD.Print($"RING PROGRESSIVE: {parts} batched, {unbatched} live source parts, {shapes} shapes");
        return true;
    }

    private static bool VisibleSource(MeshInstance3D mesh) =>
        mesh.Name.ToString().EndsWith("-mesh", System.StringComparison.Ordinal) &&
        mesh.Mesh is not null && mesh.IsVisibleInTree();

}
