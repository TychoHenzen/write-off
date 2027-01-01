using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Game.Ring;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Smoke;

/// <summary>Proves the ring draws the original triangles, layers and materials in batches, not simplified wrecks.</summary>
public partial class WreckBatchSmoke : Node
{
    [Export]
    public RingField Ring { get; set; } = null!;

    public override async void _Ready()
    {
        await Ring.BuildAsync();
        RingReadoutChecks.ExpectReady(Ring);
        foreach (var body in Ring.Bodies)
        {
            CheckWreck(body);
        }

        var wreck = Ring.Bodies[0];
        var parts = wreck.RenderBatches.Chunks.SelectMany(chunk => chunk.Parts).ToList();

        var part = parts.First(entry => entry.Signs.Count > 0);
        var sign = part.Signs[0];
        var signLocal = sign.Transform;
        await SmokeChecks.PhysicsFrames(GetTree(), 5);
        SmokeChecks.ExpectEqual(sign.GlobalTransform.IsEqualApprox(wreck.GlobalTransform * signLocal), true, "the original sign follows the tumbling wreck");
        var bounds = WreckParts.PointOf(wreck, part.Id.Value);
        SmokeChecks.ExpectBelow(bounds.DistanceTo(wreck.ToGlobal(part.HullMesh.GetAabb().GetCenter())), 0.001f, "the cut target's exact world position");
        var mesh = WreckParts.Detach(wreck, part.Id.Value);
        SmokeChecks.ExpectEqual(mesh.Mesh == part.HullMesh && !mesh.TopLevel, true, "the actual mesh and body transform restored for cargo");
        SmokeChecks.ExpectEqual(sign.GetParent() == mesh && sign.Transform.IsEqualApprox(signLocal), true, "the original sign restored for cargo");
        SmokeChecks.ExpectEqual(PartNodes.OverlayOf(wreck, part.Id).Mesh == part.PaintMesh, true, "the actual scanner paint restored for cargo");
        mesh.QueueFree();
        await SmokeChecks.PhysicsFrames(GetTree(), 2);
        foreach (var chunk in wreck.RenderBatches.Chunks)
        {
            CheckChunk(chunk);
        }

        GD.Print($"WRECK BATCH: parts={parts.Count}, chunks={wreck.RenderBatches.Chunks.Count()}, exact triangle/material/paint parity after removal");
        SmokeChecks.Pass(this);
    }

    private static void CheckWreck(WreckBody body)
    {
        var parts = body.RenderBatches.Chunks.SelectMany(chunk => chunk.Parts).ToList();
        SmokeChecks.ExpectEqual(parts.Count, body.GetChildren().OfType<CollisionShape3D>().Count(), "the original collision shapes and batched parts");
        SmokeChecks.ExpectEqual(parts.All(part => PartNodes.MeshOf(body, part.Id) == part.Hull && part.Hull.TopLevel && part.Hull.Mesh is null
            && part.Signs.All(sign => sign.GetParent() == body)), true, "the original source nodes remain queryable and signs stay live");
        foreach (var chunk in body.RenderBatches.Chunks)
        {
            CheckChunk(chunk);
        }

        GD.Print($"WRECK BATCH: seed={body.Seed}, parts={parts.Count}, groups={body.RenderBatches.Chunks.Sum(chunk => chunk.Root.GetChildCount())}");
    }

    private static void CheckChunk(WreckRenderChunk chunk)
    {
        var expected = chunk.Parts.SelectMany(part => part.Surfaces()).GroupBy(surface => surface.Key).ToList();
        var nodes = chunk.Root.GetChildren().OfType<MeshInstance3D>().ToList();
        SmokeChecks.ExpectEqual(nodes.Count, expected.Count, "the batch's material groups");
        for (var index = 0; index < nodes.Count; index++)
        {
            CheckGroup(expected[index], nodes[index]);
        }
    }

    private static void CheckGroup(IGrouping<WreckSurfaceKey, WreckSurface> original, MeshInstance3D node)
    {
        var key = original.Key;
        SmokeChecks.ExpectEqual(node.Layers == key.Layers && node.CastShadow == key.Shadow && node.MaterialOverlay == key.Overlay
            && node.Mesh.SurfaceGetMaterial(0) == key.Material, true, "the exact material, overlay, layer and shadow");
        var expected = original.SelectMany(surface => Triangles(surface.Mesh.SurfaceGetArrays(surface.Index))).ToList();
        var actual = Triangles(node.Mesh.SurfaceGetArrays(0)).ToList();
        var mismatch = expected.Zip(actual).Select((pair, index) => (pair, index)).FirstOrDefault(entry => !entry.pair.First.Matches(entry.pair.Second));
        if (expected.Count != actual.Count || mismatch.pair.First is not null)
        {
            GD.Print($"BATCH MISMATCH: format={key.Format}, actual format={((ArrayMesh)node.Mesh).SurfaceGetFormat(0)}, groups={original.Count()}, expected={expected.Count}, actual={actual.Count}, first={mismatch.index}, wanted={mismatch.pair.First}, got={mismatch.pair.Second}");
        }
        SmokeChecks.ExpectEqual(expected.Count == actual.Count && expected.Zip(actual).All(pair => pair.First.Matches(pair.Second)),
            true, "the exact ordered vertices and attributes of every triangle");
    }

    private static IEnumerable<VertexData> Triangles(Godot.Collections.Array arrays)
    {
        // Static assembled parts have no custom or skinning attributes. If future art does, do not claim parity without checking them.
        for (var slot = (int)Mesh.ArrayType.Custom0; slot <= (int)Mesh.ArrayType.Weights; slot++)
        {
            SmokeChecks.ExpectEqual(arrays[slot].VariantType, Variant.Type.Nil, "an unsupported custom/skinning attribute");
        }

        var vertices = arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
        var normals = arrays[(int)Mesh.ArrayType.Normal].AsVector3Array();
        var tangent = arrays[(int)Mesh.ArrayType.Tangent].AsFloat32Array();
        var uv = arrays[(int)Mesh.ArrayType.TexUV].AsVector2Array();
        var uv2 = arrays[(int)Mesh.ArrayType.TexUV2].AsVector2Array();
        var colour = arrays[(int)Mesh.ArrayType.Color].AsColorArray();
        var indices = arrays[(int)Mesh.ArrayType.Index];
        var order = indices.VariantType == Variant.Type.Nil ? Enumerable.Range(0, vertices.Length) : indices.AsInt32Array();
        foreach (var at in order)
        {
            var t = at * 4;
            yield return new VertexData(vertices[at], normals.Length == 0 ? null : normals[at],
                tangent.Length == 0 ? null : new Vector4(tangent[t], tangent[t + 1], tangent[t + 2], tangent[t + 3]),
                colour.Length == 0 ? null : colour[at], uv.Length == 0 ? null : uv[at], uv2.Length == 0 ? null : uv2[at]);
        }
    }

    private sealed record VertexData(Vector3 Position, Vector3? Normal, Vector4? Tangent, Color? Colour, Vector2? Uv, Vector2? Uv2)
    {
        public bool Matches(VertexData other) => Position == other.Position
            && Near(Normal, other.Normal) && Near(Tangent, other.Tangent) && Colour == other.Colour
            && Uv == other.Uv && Uv2 == other.Uv2;

        // The engine octahedrally encodes unit normals and tangents again on Commit.
        private const float NormalQuantization = 0.0002f;
        private static bool Near(Vector3? a, Vector3? b) => a == b || a is { } first && b is { } second && first.DistanceTo(second) < NormalQuantization;
        private static bool Near(Vector4? a, Vector4? b) => a == b || a is { } first && b is { } second && first.DistanceTo(second) < NormalQuantization;
    }
}
