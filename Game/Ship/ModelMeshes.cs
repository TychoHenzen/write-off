using System;
using System.Linq;
using Godot;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;
using WriteOff.Game.Common;

namespace WriteOff.Game.Ship;

/// <summary>
/// Builds the mesh of a part drawn as a model: the model's mesh with its vertices moved into the part's box in the
/// ship's frame, where a box part's mesh has them too. So a model shares every node a box uses, and a surface's
/// texture keeps the same size on both.
/// </summary>
public static class ModelMeshes
{
    /// <summary>
    /// The model's mesh placed in <paramref name="part"/>, wearing its skin or else <paramref name="surface"/>.
    /// </summary>
    public static ArrayMesh Fit(ModelLook model, Part part, Material surface)
    {
        model = model.For(part.Shape.Bounds());
        var bounds = model.Mesh.GetAabb().ToNumerics();
        var fit = Placing(model, part, bounds).ToGodot();
        var mesh = new ArrayMesh();
        for (var index = 0; index < model.Mesh.GetSurfaceCount(); index++)
        {
            var arrays = Moved(model.Mesh.SurfaceGetArrays(index), fit);
            mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
            mesh.SurfaceSetMaterial(index, model.Skin ?? surface);
        }

        return mesh;
    }

    // A model that fills its box takes the box whole axis for axis, one that faces fore or into the room turns to it,
    // and any other stands upright.
    private static System.Numerics.Matrix4x4 Placing(ModelLook model, Part part, Box bounds)
    {
        if (model.FillsBox)
        {
            return ModelFit.Stretched(bounds, part.Shape.Bounds());
        }

        return model.FacesFore ? ModelFacing.Fore(part, bounds)
            : model.FacesRoom ? ModelFacing.Into(part, bounds)
            : ModelFit.Into(part, bounds);
    }

    // A stretch bends normals the other way to the surface, so they move by the inverse transpose.
    private static Godot.Collections.Array Moved(Godot.Collections.Array arrays, Transform3D fit)
    {
        var normals = fit.Basis.Inverse().Transposed();
        Map(arrays, Mesh.ArrayType.Vertex, vertex => fit * vertex);
        Map(arrays, Mesh.ArrayType.Normal, normal => (normals * normal).Normalized());
        var slot = (int)Mesh.ArrayType.Tangent;
        if (arrays[slot].VariantType != Variant.Type.Nil)
        {
            arrays[slot] = Tangents(arrays[slot].AsFloat32Array(), fit.Basis);
        }

        return arrays;
    }

    private static void Map(Godot.Collections.Array arrays, Mesh.ArrayType type, Func<Vector3, Vector3> move)
    {
        var slot = (int)type;
        arrays[slot] = arrays[slot].AsVector3Array().Select(move).ToArray();
    }

    // Each tangent is x, y, z and the sign of its bitangent, which a turn or stretch leaves as it is.
    private static float[] Tangents(float[] tangents, Basis basis)
    {
        for (var at = 0; at + 3 < tangents.Length; at += 4)
        {
            var moved = (basis * new Vector3(tangents[at], tangents[at + 1], tangents[at + 2])).Normalized();
            (tangents[at], tangents[at + 1], tangents[at + 2]) = (moved.X, moved.Y, moved.Z);
        }

        return tangents;
    }
}
