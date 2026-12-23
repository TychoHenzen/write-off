using System;
using System.Linq;
using Godot;

namespace WriteOff.Game.Ship;

/// <summary>
/// Finds where the screen of a fitted model is, from the model's own mesh, so words shown on it follow the model rather
/// than the box it stands for.
/// </summary>
public static class ModelScreen
{
    // ASSUMPTION: the screen is the model cell at the 13th slot of the palette strip, which the fittings script draws,
    // so the vertices of its faces are the ones whose U coordinate lies there.
    public const float Cell = 12.5f / 16;

    private const float CellTolerance = 0.01f;

    /// <summary>
    /// The bounds, in the mesh's own frame, of the faces whose texture coordinates lie in the screen cell, or null
    /// when the mesh has none.
    /// </summary>
    public static Aabb? Of(Mesh mesh)
    {
        var surfaces = Enumerable.Range(0, mesh.GetSurfaceCount());
        var points = surfaces.SelectMany(surface => OnScreen(mesh, surface)).ToList();
        if (points.Count == 0)
        {
            return null;
        }

        var low = points.Aggregate((a, b) => new Vector3(Math.Min(a.X, b.X), Math.Min(a.Y, b.Y), Math.Min(a.Z, b.Z)));
        var high = points.Aggregate((a, b) => new Vector3(Math.Max(a.X, b.X), Math.Max(a.Y, b.Y), Math.Max(a.Z, b.Z)));
        return new Aabb(low, high - low);
    }

    private static Vector3[] OnScreen(Mesh mesh, int surface)
    {
        var arrays = mesh.SurfaceGetArrays(surface);
        var points = arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
        var cells = arrays[(int)Mesh.ArrayType.TexUV].AsVector2Array();
        return [.. points.Where((_, at) => at < cells.Length && Math.Abs(cells[at].X - Cell) < CellTolerance)];
    }
}
