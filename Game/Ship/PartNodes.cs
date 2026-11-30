using System.Linq;
using Godot;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;
using WriteOff.Game.Common;

namespace WriteOff.Game.Ship;

/// <summary>Builds the nodes that show a part and let it collide: a convex shape and a flat-shaded mesh.</summary>
public static class PartNodes
{
    /// <summary>
    /// Adds the part's collision shape and mesh to <paramref name="body"/>. The shape is named after the part, which is
    /// how a ray hit finds the part it struck.
    /// </summary>
    public static void Add(CollisionObject3D body, Part part, Material material)
    {
        body.AddChild(new CollisionShape3D { Name = part.Id.Value, Shape = BuildShape(part.Shape) });
        body.AddChild(new MeshInstance3D { Name = MeshName(part.Id), Mesh = BuildMesh(part.Shape, material) });
    }

    /// <summary>Gives the part's nodes on <paramref name="body"/> the part's new shape, after a slice.</summary>
    public static void Reshape(Node body, Part part, Material material)
    {
        body.GetNode<CollisionShape3D>(part.Id.Value).Shape = BuildShape(part.Shape);
        body.GetNode<MeshInstance3D>(MeshName(part.Id)).Mesh = BuildMesh(part.Shape, material);
    }

    /// <summary>Moves the part's shape and mesh to another body, keeping them where they are in the world.</summary>
    public static void Move(Node from, Node to, PartId part)
    {
        from.GetNode(part.Value).Reparent(to);
        from.GetNode(MeshName(part)).Reparent(to);
    }

    private static string MeshName(PartId part) => $"{part.Value}-mesh";

    private static ConvexPolygonShape3D BuildShape(Prism shape) =>
        new ConvexPolygonShape3D { Points = shape.Corners().Select(corner => corner.ToGodot()).ToArray() };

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
