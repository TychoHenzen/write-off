using System.Linq;
using Godot;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;
using WriteOff.Game.Common;

namespace WriteOff.Game.Ship;

/// <summary>
/// Builds the nodes that show a part and let it collide: a convex shape, a mesh on the hull layer, which is the part's
/// box, its model or the shape of a melted cable, drawn over with the marks of the ship's past, and under that mesh, so
/// they go wherever the mesh goes, a painted twin on the material overlay's layer and the part's signs.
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
        body.AddChild(mesh);
        Draw(body, part, look);
        PartSigns.Add(mesh, part, look);
        DeadScreens.Show(mesh, part);
    }

    /// <summary>Gives the part's nodes on <paramref name="body"/> the part's new shape, after a slice.</summary>
    public static void Reshape(Node body, Part part, PartLook look)
    {
        body.GetNode<CollisionShape3D>(part.Id.Value).Shape = BuildShape(part.Shape);
        Draw(body, part, look);
    }

    private static void Draw(Node body, Part part, PartLook look)
    {
        var mesh = MeshOf(body, part.Id);
        mesh.Mesh = MeshFor(part, look);
        mesh.MaterialOverlay = look.Mark;
        var overlay = OverlayOf(body, part.Id);
        overlay.Mesh = mesh.Mesh;
        overlay.MaterialOverride = look.Overlay;
    }

    /// <summary>
    /// The mesh that shows <paramref name="part"/> in the ship's frame: its box, its model or a melted cable, with the
    /// frozen fluid around its leak if it is a pipe that leaked.
    /// </summary>
    public static ArrayMesh MeshFor(Part part, PartLook look)
    {
        var mesh = look switch
        {
            { Model: { } model } => ModelMeshes.Fit(model, part, look.Surface),
            { Melted: { } melted } => MeltedCable.Build(part.Shape, look.Surface, melted),
            _ => BoxMeshes.Build(part.Shape, look.Surface),
        };
        FrozenLeak.AddTo(mesh, part.Shape, look);
        return mesh;
    }

    /// <summary>The part's mesh on <paramref name="body"/>.</summary>
    public static MeshInstance3D MeshOf(Node body, PartId part) => body.GetNode<MeshInstance3D>(MeshName(part));

    /// <summary>The part's mesh on <paramref name="body"/>, or null once the part was cut off it.</summary>
    public static MeshInstance3D? FindMesh(Node body, PartId part) =>
        body.GetNodeOrNull<MeshInstance3D>(MeshName(part));

    /// <summary>The part's painted twin on <paramref name="body"/>, under its mesh.</summary>
    public static MeshInstance3D OverlayOf(Node body, PartId part) =>
        MeshOf(body, part).GetNode<MeshInstance3D>(OverlayName);

    /// <summary>Moves the part's shape and mesh to another body, keeping them where they are in the world.</summary>
    public static void Move(Node from, Node to, PartId part)
    {
        from.GetNode(part.Value).Reparent(to);
        from.GetNode(MeshName(part)).Reparent(to);
        ShapeOrder.Moved(from);
        ShapeOrder.Moved(to);
    }

    private static string MeshName(PartId part) => $"{part.Value}-mesh";

    private static ConvexPolygonShape3D BuildShape(Prism shape) =>
        new ConvexPolygonShape3D { Points = shape.Corners().Select(corner => corner.ToGodot()).ToArray() };
}
