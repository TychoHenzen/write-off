using Godot;
using WriteOff.Core.Geometry;
using WriteOff.Game.Common;

namespace WriteOff.Game.Ship;

/// <summary>Builds the mesh of a part drawn as its own shape: one flat face per face of its prism.</summary>
public static class BoxMeshes
{
    public static ArrayMesh Build(Prism shape, Material material)
    {
        using var tool = new SurfaceTool();
        tool.Begin(Mesh.PrimitiveType.Triangles);
        tool.SetMaterial(material);
        foreach (var face in shape.Faces())
        {
            AddFace(tool, face);
        }

        return tool.Commit();
    }

    // Godot treats clockwise triangles as front faces, and Core's loops run counter-clockwise, so each fan runs
    // backwards around its loop.
    private static void AddFace(SurfaceTool tool, PrismFace face)
    {
        tool.SetNormal(face.Normal.ToGodot());
        for (var corner = 1; corner + 1 < face.Loop.Count; corner++)
        {
            tool.AddVertex(face.Loop[0].ToGodot());
            tool.AddVertex(face.Loop[corner + 1].ToGodot());
            tool.AddVertex(face.Loop[corner].ToGodot());
        }
    }
}
