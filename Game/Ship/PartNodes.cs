using System.Linq;
using Godot;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;
using WriteOff.Game.Common;

namespace WriteOff.Game.Ship;

/// <summary>
/// Builds the nodes that show a part and let it collide: a convex shape, a mesh on the hull layer, which is the part's
/// box or its model, drawn over with the marks of the ship's past, and under that mesh, so they go wherever the mesh
/// goes, a painted twin on the material overlay's layer and the part's signs.
/// </summary>
public static class PartNodes
{
    private const string OverlayName = "material-overlay";

    /// <summary>
    /// Adds the part's collision shape and mesh to <paramref name="body"/>. The shape is named after the part, which is
    /// how a ray hit finds the part it struck.
    /// </summary>
    public static void Add(CollisionObject3D body, Part part, PartLook look)
    {
        body.AddChild(new CollisionShape3D { Name = part.Id.Value, Shape = BuildShape(part.Shape) });
        var mesh = new MeshInstance3D { Name = MeshName(part.Id), Layers = RenderLayers.Only(RenderLayers.Hull) };
        mesh.AddChild(new MeshInstance3D
        {
            Name = OverlayName,
            Layers = RenderLayers.Only(RenderLayers.MaterialOverlay),
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        });
        PartSigns.Add(mesh, part);
        body.AddChild(mesh);
        Reshape(body, part, look);
    }

    /// <summary>Gives the part's nodes on <paramref name="body"/> the part's new shape, after a slice.</summary>
    public static void Reshape(Node body, Part part, PartLook look)
    {
        body.GetNode<CollisionShape3D>(part.Id.Value).Shape = BuildShape(part.Shape);
        var mesh = MeshOf(body, part.Id);
        mesh.Mesh = MeshFor(part, look);
        mesh.MaterialOverlay = look.Mark;
        var overlay = OverlayOf(body, part.Id);
        overlay.Mesh = mesh.Mesh;
        overlay.MaterialOverride = look.Overlay;
    }

    /// <summary>The mesh that shows <paramref name="part"/> in the ship's frame: its box, or its model.</summary>
    public static ArrayMesh MeshFor(Part part, PartLook look) => look.Model is { } model
        ? ModelMeshes.Fit(model, part, look.Surface)
        : BuildMesh(part.Shape, look.Surface);

    /// <summary>The part's mesh on <paramref name="body"/>.</summary>
    public static MeshInstance3D MeshOf(Node body, PartId part) => body.GetNode<MeshInstance3D>(MeshName(part));

    /// <summary>The part's painted twin on <paramref name="body"/>, under its mesh.</summary>
    public static MeshInstance3D OverlayOf(Node body, PartId part) =>
        MeshOf(body, part).GetNode<MeshInstance3D>(OverlayName);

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
