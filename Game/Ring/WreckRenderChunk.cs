using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Game.Common;

namespace WriteOff.Game.Ring;

/// <summary>A small wreck section; only this section is rebuilt when one of its parts is crushed or removed.</summary>
internal sealed class WreckRenderChunk(Node3D root, List<WreckRenderPart> parts)
{
    private bool _dirty;

    internal IReadOnlyList<WreckRenderPart> Parts => parts;
    internal Node3D Root => root;

    public void Build()
    {
        Nodes.Discard(root.GetChildren());
        foreach (var group in parts.SelectMany(part => part.Surfaces()).GroupBy(surface => surface.Key))
        {
            root.AddChild(Merge(group));
        }
    }

    public async Task BuildAsync(RingFrameBudget budget)
    {
        Nodes.Discard(root.GetChildren());
        foreach (var group in parts.SelectMany(part => part.Surfaces()).GroupBy(surface => surface.Key))
        {
            root.AddChild(Merge(group));
            await budget.Checkpoint();
        }
    }

    public void Release(WreckRenderPart part)
    {
        parts.Remove(part);
        part.Release();
        if (_dirty)
        {
            return;
        }

        _dirty = true;
        Callable.From(Rebuild).CallDeferred();
    }

    private void Rebuild()
    {
        _dirty = false;
        if (GodotObject.IsInstanceValid(root) && root.IsInsideTree() && !root.IsQueuedForDeletion())
        {
            Build();
        }
    }

    private static MeshInstance3D Merge(IGrouping<WreckSurfaceKey, WreckSurface> surfaces)
    {
        using var tool = new SurfaceTool();
        tool.Begin(Mesh.PrimitiveType.Triangles);
        foreach (var surface in surfaces)
        {
            tool.AppendFrom(surface.Mesh, surface.Index, Transform3D.Identity);
        }

        var key = surfaces.Key;
        tool.SetMaterial(key.Material);
        return new MeshInstance3D
        {
            Mesh = tool.Commit(),
            MaterialOverlay = key.Overlay,
            Layers = key.Layers,
            CastShadow = key.Shadow,
        };
    }
}
