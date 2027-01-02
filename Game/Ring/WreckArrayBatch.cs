using System.Collections.Generic;
using System.Linq;
using Godot;
using MeshArrays = Godot.Collections.Array;

namespace WriteOff.Game.Ring;

/// <summary>Joins already wreck-local static triangle streams, without transforming each surface again.</summary>
internal static class WreckArrayBatch
{
    internal static ArrayMesh? TryBuild(IGrouping<WreckSurfaceKey, WreckSurface> surfaces)
    {
        var items = surfaces.ToList();
        if (items.Any(surface => surface.Mesh.SurfaceGetPrimitiveType(surface.Index) != Mesh.PrimitiveType.Triangles))
        {
            return null;
        }

        var arrays = items.Select(surface => surface.Mesh.SurfaceGetArrays(surface.Index)).ToList();
        if (!Supported(arrays))
        {
            return null;
        }

        return BuildMesh(arrays, items, surfaces.Key.Material);
    }

    private static ArrayMesh BuildMesh(
        IReadOnlyList<MeshArrays> arrays, IReadOnlyList<WreckSurface> items, Material? material)
    {
        var joined = new MeshArrays();
        joined.Resize((int)Mesh.ArrayType.Max);
        for (var slot = 0; slot < (int)Mesh.ArrayType.Custom0; slot++)
        {
            joined[slot] = WreckArrayStreams.JoinStream(arrays, slot);
        }

        var index = (int)Mesh.ArrayType.Index;
        if (arrays[0][index].VariantType != Variant.Type.Nil)
        {
            joined[index] = WreckArrayStreams.JoinIndices(arrays, items);
        }

        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, joined);
        mesh.SurfaceSetMaterial(0, material);
        return mesh;
    }

    private static bool Supported(IReadOnlyList<MeshArrays> arrays)
    {
        if (arrays[0][(int)Mesh.ArrayType.Vertex].VariantType != Variant.Type.PackedVector3Array)
        {
            return false;
        }

        for (var slot = 0; slot < (int)Mesh.ArrayType.Max; slot++)
        {
            var kind = arrays[0][slot].VariantType;
            if (!SupportedSlot(slot, kind) || arrays.Any(array => array[slot].VariantType != kind))
            {
                return false;
            }
        }

        return true;
    }

    private static bool SupportedSlot(int slot, Variant.Type kind)
    {
        if (slot >= (int)Mesh.ArrayType.Custom0 && slot <= (int)Mesh.ArrayType.Weights)
        {
            return kind == Variant.Type.Nil;
        }

        if (slot == (int)Mesh.ArrayType.Index)
        {
            return kind is Variant.Type.Nil or Variant.Type.PackedInt32Array;
        }

        return kind is Variant.Type.Nil or Variant.Type.PackedVector3Array or Variant.Type.PackedVector2Array
            or Variant.Type.PackedFloat32Array or Variant.Type.PackedColorArray;
    }

}
