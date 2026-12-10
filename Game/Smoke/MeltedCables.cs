using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Smoke;

/// <summary>
/// What the scripted checks expect of cables a fire melted: each is drawn as a melted cable, collides as its box, and
/// has its copper core running inside that box, so the cable is drawn where a ray hits it.
/// </summary>
public static class MeltedCables
{
    // A box is drawn as 12 triangles, and collides as its 8 corners. A melted cable's core is its second surface.
    private const int BoxFaceCorners = 36;
    private const int BoxCorners = 8;
    private const int CoreSurface = 1;

    // In metres: how far a core's corner may stray out of its box by rounding alone.
    private const float Rounding = 0.001f;

    public static void Expect(ShipView ship, IReadOnlyList<Part> cables)
    {
        var art = ship.Art.MeltedCable ?? throw new InvalidOperationException("The bay draws no melted cable.");
        var melted = cables.Count(cable => IsMelted(MeshOf(ship, cable.Id), art));
        SmokeChecks.ExpectEqual(melted, cables.Count, "the burnt room's cables drawn as melted cables");
        var boxes = cables.Count(cable => IsBox(ColliderOf(ship, cable.Id)));
        SmokeChecks.ExpectEqual(boxes, cables.Count, "the burnt room's cables colliding as their boxes");
        var cored = cables.Count(cable => CoreInBox(ship, cable));
        SmokeChecks.ExpectEqual(cored, cables.Count, "the burnt room's cables whose copper core runs in their box");
    }

    // A melted cable is drawn as a sheath of far more corners than a box over a bare copper core, with no overlay.
    private static bool IsMelted(MeshInstance3D mesh, MeltedCableArt art)
    {
        var drawn = Enumerable.Range(0, mesh.Mesh.GetSurfaceCount()).Select(mesh.Mesh.SurfaceGetMaterial);
        return mesh.MaterialOverlay is null && drawn.SequenceEqual([art.Sheath, art.Core])
            && mesh.Mesh.GetFaces().Length > BoxFaceCorners;
    }

    private static bool IsBox(Shape3D shape) => shape is ConvexPolygonShape3D { Points.Length: BoxCorners };

    // The mesh and the part's box are both in the ship's frame.
    private static bool CoreInBox(ShipView ship, Part cable)
    {
        var bounds = cable.Shape.Bounds();
        var size = bounds.Size.ToGodot();
        var box = new Aabb(bounds.Center.ToGodot() - (size / 2), size).Grow(Rounding);
        var mesh = (ArrayMesh)MeshOf(ship, cable.Id).Mesh;
        var core = mesh.SurfaceGetArrays(CoreSurface)[(int)Mesh.ArrayType.Vertex].AsVector3Array();
        return core.All(box.HasPoint);
    }

    private static MeshInstance3D MeshOf(ShipView ship, PartId part) => PartNodes.MeshOf(ship.Bodies.Of(part), part);

    private static Shape3D ColliderOf(ShipView ship, PartId part) =>
        ship.Bodies.Of(part).GetNode<CollisionShape3D>(part.Value).Shape;
}
