using System.Linq;
using Godot;
using WriteOff.Game.Ring;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Smoke;

/// <summary>Checks every live batch against its exact original source geometry and render settings.</summary>
internal static class WreckBatchParity
{
    internal static void CheckWreck(WreckBody body)
    {
        var parts = body.RenderBatches.Chunks.SelectMany(chunk => chunk.Parts).ToList();
        SmokeChecks.ExpectEqual(parts.Count, body.GetChildren().OfType<CollisionShape3D>().Count(),
            "the original collision shapes and batched parts");
        SmokeChecks.ExpectEqual(parts.All(part => SourceRemains(body, part)),
            true, "the original source nodes remain queryable and signs stay live");
        foreach (var chunk in body.RenderBatches.Chunks)
        {
            CheckChunk(chunk);
        }

        var groups = body.RenderBatches.Chunks.Sum(chunk => chunk.Root.GetChildCount());
        GD.Print($"WRECK BATCH: seed={body.Seed}, parts={parts.Count}, groups={groups}");
    }

    private static bool SourceRemains(WreckBody body, WreckRenderPart part) =>
        PartNodes.MeshOf(body, part.Id) == part.Hull && part.Hull.TopLevel && part.Hull.Mesh is null
        && part.Signs.All(sign => sign.GetParent() == body);

    internal static void CheckChunk(WreckRenderChunk chunk)
    {
        var expected = chunk.Parts.SelectMany(part => part.Surfaces()).GroupBy(surface => surface.Key).ToList();
        var nodes = chunk.Root.GetChildren().OfType<MeshInstance3D>().ToList();
        SmokeChecks.ExpectEqual(nodes.Count, expected.Count, "the batch's material groups");
        SmokeChecks.ExpectEqual(chunk.DirectGroups, expected.Count,
            "all actual static material groups are joined directly");
        for (var index = 0; index < nodes.Count; index++)
        {
            CheckMaterials(expected[index].Key, nodes[index]);
            CheckTriangles(expected[index], nodes[index]);
        }
    }

    private static void CheckMaterials(WreckSurfaceKey key, MeshInstance3D node)
    {
        var sameLayer = node.Layers == key.Layers && node.CastShadow == key.Shadow;
        var sameMaterials = node.MaterialOverlay == key.Overlay
            && node.Mesh.SurfaceGetMaterial(0) == key.Material;
        SmokeChecks.ExpectEqual(sameLayer && sameMaterials, true,
            "the exact material, overlay, layer and shadow");
    }

    private static void CheckTriangles(IGrouping<WreckSurfaceKey, WreckSurface> original, MeshInstance3D node)
    {
        var expected = original.SelectMany(surface =>
            new WreckVertexStreams(surface.Mesh.SurfaceGetArrays(surface.Index)).Triangles()).ToList();
        var actual = new WreckVertexStreams(node.Mesh.SurfaceGetArrays(0)).Triangles().ToList();
        var mismatch = expected.Zip(actual).Select((pair, index) => (pair, index))
            .FirstOrDefault(entry => !entry.pair.First.Matches(entry.pair.Second));
        var same = expected.Count == actual.Count && mismatch.pair.First is null;
        if (!same)
        {
            GD.Print($"BATCH MISMATCH: format={original.Key.Format}, expected={expected.Count}, "
                + $"actual={actual.Count}, first={mismatch.index}, wanted={mismatch.pair.First}, "
                + $"got={mismatch.pair.Second}");
        }

        SmokeChecks.ExpectEqual(same, true, "the exact ordered vertices and attributes of every triangle");
    }
}
