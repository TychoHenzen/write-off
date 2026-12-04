using System.Linq;
using Godot;
using WriteOff.Core.Geometry;

namespace WriteOff.Game.Common;

/// <summary>Converts Core's triangle meshes into Godot meshes.</summary>
public static class Meshes
{
    /// <summary>
    /// A mesh with the points and triangles of <paramref name="mesh"/>, shaded smoothly across its edges. A CSG node
    /// shades a face flat when all three of its normals match, which they do when a mesh has none.
    /// </summary>
    public static ArrayMesh ToGodot(this IndexedMesh mesh)
    {
        var arrays = new Godot.Collections.Array();
        arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex] = mesh.Vertices.Select(vertex => vertex.ToGodot()).ToArray();
        arrays[(int)Mesh.ArrayType.Index] = mesh.Triangles.ToArray();
        var tool = new SurfaceTool();
        tool.CreateFromArrays(arrays);
        tool.GenerateNormals();
        return tool.Commit();
    }
}
