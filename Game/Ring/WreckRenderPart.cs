using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Ring;

/// <summary>Retains the exact meshes of one part while its geometry is rendered in a shared wreck batch.</summary>
internal sealed class WreckRenderPart(PartId id, MeshInstance3D hull, MeshInstance3D paint)
{
    public PartId Id { get; } = id;
    public MeshInstance3D Hull { get; } = hull;
    public MeshInstance3D Paint { get; } = paint;
    public ArrayMesh HullMesh { get; } = (ArrayMesh)hull.Mesh;
    public ArrayMesh PaintMesh { get; } = (ArrayMesh)paint.Mesh;

    public IEnumerable<WreckSurface> Surfaces()
    {
        return WreckSurface.Of(Hull, HullMesh).Concat(WreckSurface.Of(Paint, PaintMesh));
    }

    public void Batch()
    {
        Hull.Mesh = null;
        Paint.Mesh = null;
    }

    public void Release()
    {
        Hull.Mesh = HullMesh;
        Paint.Mesh = PaintMesh;
    }

    public static WreckRenderPart Of(WreckBody body, PartId id) =>
        new(id, PartNodes.MeshOf(body, id), PartNodes.OverlayOf(body, id));
}
