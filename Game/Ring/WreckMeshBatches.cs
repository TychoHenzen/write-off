using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Ring;

/// <summary>Renders the intact parts of a ring wreck in exact local-coordinate mesh batches.</summary>
public sealed class WreckMeshBatches(WreckBody body)
{
    private const int PartsPerChunk = 128;
    private readonly Dictionary<PartId, (WreckRenderPart Part, WreckRenderChunk Chunk)> _parts = [];

    internal IEnumerable<WreckRenderChunk> Chunks => _parts.Values.Select(part => part.Chunk).Distinct();

    public void Build(IEnumerable<PartId> ids)
    {
        foreach (var chunk in ids.Chunk(PartsPerChunk))
        {
            Add(chunk);
        }
    }

    public async Task BuildAsync(IEnumerable<PartId> ids, RingFrameBudget budget)
    {
        foreach (var section in ids.Chunk(PartsPerChunk))
        {
            // Own every incomplete node in the scene. The original source meshes stay visible until the complete
            // section is ready, then the batch takes their place atomically without a gap or duplicate rendering.
            var root = new Node3D { Name = "Batch", Visible = false };
            body.AddChild(root, true);
            var parts = section.Select(id => WreckRenderPart.Of(body, id)).ToList();
            var chunk = new WreckRenderChunk(root, parts);
            await chunk.BuildAsync(budget);
            foreach (var part in parts)
            {
                _parts.Add(part.Id, (part, chunk));
                part.Batch();
            }

            root.Visible = true;
            await budget.Checkpoint();
        }
    }

    public Aabb BoundsOf(PartId id) => _parts.TryGetValue(id, out var batched)
        ? batched.Part.HullMesh.GetAabb() : PartNodes.MeshOf(body, id).GetAabb();

    /// <summary>Restores a part's original render mesh before it is flattened or taken from the wreck.</summary>
    public void Release(PartId id)
    {
        if (this._parts.Remove(id, out var batched))
        {
            batched.Chunk.Release(batched.Part);
        }
    }

    private void Add(IEnumerable<PartId> ids)
    {
        var root = new Node3D { Name = "Batch" };
        var parts = ids.Select(id => WreckRenderPart.Of(body, id)).ToList();
        var chunk = new WreckRenderChunk(root, parts);
        chunk.Build();
        foreach (var part in parts)
        {
            _parts.Add(part.Id, (part, chunk));
            part.Batch();
        }

        body.AddChild(root, true);
    }
}
