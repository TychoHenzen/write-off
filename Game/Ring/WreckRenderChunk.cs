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

    internal int DirectGroups { get; private set; }
    internal IReadOnlyList<WreckRenderPart> Parts => parts;
    internal Node3D Root => root;

    public void Build()
    {
        Nodes.Discard(root.GetChildren());
        DirectGroups = 0;
        foreach (var group in parts.SelectMany(part => part.Surfaces()).GroupBy(surface => surface.Key))
        {
            root.AddChild(Merge(group));
        }
    }

    public async Task BuildAsync(RingFrameBudget budget)
    {
        Nodes.Discard(root.GetChildren());
        DirectGroups = 0;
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

    private MeshInstance3D Merge(IGrouping<WreckSurfaceKey, WreckSurface> surfaces)
    {
        var direct = WreckArrayBatch.TryBuild(surfaces);
        if (direct is not null)
        {
            DirectGroups++;
        }

        var key = surfaces.Key;
        return new MeshInstance3D
        {
            Mesh = direct ?? Append(surfaces),
            MaterialOverlay = key.Overlay,
            Layers = key.Layers,
            CastShadow = key.Shadow,
        };
    }

    // Retain the original path for unfamiliar surface formats rather than dropping any vertex attributes.
    private static ArrayMesh Append(IGrouping<WreckSurfaceKey, WreckSurface> surfaces)
    {
        using var tool = new SurfaceTool();
        tool.Begin(Mesh.PrimitiveType.Triangles);
        foreach (var surface in surfaces)
        {
            tool.AppendFrom(surface.Mesh, surface.Index, Transform3D.Identity);
        }

        tool.SetMaterial(surfaces.Key.Material);
        return tool.Commit();
    }
}
