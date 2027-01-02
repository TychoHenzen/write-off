using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Ring;

/// <summary>Retains the exact meshes of one part while its geometry is rendered in a shared wreck batch.</summary>
internal sealed class WreckRenderPart(WreckBody body, PartId id, MeshInstance3D hull, MeshInstance3D paint)
{
    private readonly Node3D[] _signs = hull.GetChildren().OfType<Node3D>().Where(node => node != paint).ToArray();

    internal IReadOnlyList<Node3D> Signs => _signs;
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
        // The source is not rendered while the exact batch is present. Stop its redundant rigid-body transform
        // propagation, but leave its named node queryable and keep the original signs moving with the wreck.
        foreach (var sign in _signs)
        {
            sign.Reparent(body, false);
        }

        Hull.TopLevel = true;
        Hull.Mesh = null;
        Paint.Mesh = null;
    }

    public void Release()
    {
        Hull.TopLevel = false;
        Hull.Transform = Transform3D.Identity;
        foreach (var sign in _signs)
        {
            sign.Reparent(Hull, false);
        }

        Hull.Mesh = HullMesh;
        Paint.Mesh = PaintMesh;
    }

    public static WreckRenderPart Of(WreckBody body, PartId id) =>
        new(body, id, PartNodes.MeshOf(body, id), PartNodes.OverlayOf(body, id));
}
