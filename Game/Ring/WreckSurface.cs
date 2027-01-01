using System.Collections.Generic;
using Godot;

namespace WriteOff.Game.Ring;

/// <summary>A surface with the source instance's exact geometry, material passes, layer and shadow settings.</summary>
internal sealed record WreckSurface(ArrayMesh Mesh, int Index, WreckSurfaceKey Key)
{
    public static IEnumerable<WreckSurface> Of(MeshInstance3D node, ArrayMesh mesh)
    {
        for (var index = 0; index < mesh.GetSurfaceCount(); index++)
        {
            var material = node.MaterialOverride ?? node.GetSurfaceOverrideMaterial(index) ?? mesh.SurfaceGetMaterial(index);
            var key = new WreckSurfaceKey(material, node.MaterialOverlay, mesh.SurfaceGetFormat(index), node.Layers, node.CastShadow);
            yield return new WreckSurface(mesh, index, key);
        }
    }
}

internal readonly record struct WreckSurfaceKey(
    Material? Material, Material? Overlay, Mesh.ArrayFormat Format, uint Layers,
    GeometryInstance3D.ShadowCastingSetting Shadow);
