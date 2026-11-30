using System.Linq;
using Godot;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;
using WriteOff.Game.Common;

namespace WriteOff.Game.Ship;

/// <summary>Builds the nodes that show a part and let it collide: a convex shape and a flat-shaded mesh.</summary>
public static class PartNodes
{
    /// <summary>Adds the part's collision shape and mesh to <paramref name="body"/>, named after the part.</summary>
    public static void Add(CollisionObject3D body, Part part, Material material)
    {
        var points = part.Shape.Corners().Select(corner => corner.ToGodot()).ToArray();
        var shape = new ConvexPolygonShape3D { Points = points };
        body.AddChild(new CollisionShape3D { Name = part.Id.Value, Shape = shape });
        body.AddChild(new MeshInstance3D { Name = $"{part.Id.Value}-mesh", Mesh = BuildMesh(part.Shape, material) });
    }

    private static ArrayMesh BuildMesh(Prism shape, Material material)
    {
        var tool = new SurfaceTool();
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
