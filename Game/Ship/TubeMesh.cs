using System.Collections.Generic;
using Godot;

namespace WriteOff.Game.Ship;

/// <summary>
/// Joins rings into the triangles of a tube. Each ring has the same number of points, which run around it
/// counter-clockwise seen from the end the tube runs toward, so every triangle faces out of the tube.
/// </summary>
internal static class TubeMesh
{
    public static void Add(SurfaceTool tool, IReadOnlyList<TubeRing> rings)
    {
        for (var ring = 0; ring + 1 < rings.Count; ring++)
        {
            Join(tool, rings[ring], rings[ring + 1]);
        }
    }

    /// <summary>
    /// Adds <paramref name="tubes"/> to <paramref name="mesh"/> as one surface drawn with <paramref name="material"/>.
    /// </summary>
    public static void Commit(ArrayMesh mesh, Material material, IEnumerable<IReadOnlyList<TubeRing>> tubes)
    {
        using var tool = new SurfaceTool();
        tool.Begin(Mesh.PrimitiveType.Triangles);
        tool.SetMaterial(material);
        foreach (var tube in tubes)
        {
            Add(tool, tube);
        }

        tool.GenerateNormals();
        tool.Index();
        tool.Commit(mesh);
    }

    // Godot treats clockwise triangles as front faces, and seen from outside the tube each pair runs clockwise.
    private static void Join(SurfaceTool tool, TubeRing near, TubeRing far)
    {
        var sides = near.Points.Count;
        for (var side = 0; side < sides; side++)
        {
            var next = (side + 1) % sides;
            Add(tool, near, side);
            Add(tool, far, side);
            Add(tool, near, next);
            Add(tool, far, side);
            Add(tool, far, next);
            Add(tool, near, next);
        }
    }

    private static void Add(SurfaceTool tool, TubeRing ring, int side)
    {
        tool.SetColor(ring.Colour);
        tool.AddVertex(ring.Points[side]);
    }
}
