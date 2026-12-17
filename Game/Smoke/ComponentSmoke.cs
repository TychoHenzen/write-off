using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;
using Material = WriteOff.Core.Materials.Material;

namespace WriteOff.Game.Smoke;

/// <summary>What the strip bench check expects of the components the bench leaves of a part.</summary>
public static class ComponentSmoke
{
    // Half a second: the fields report a body that came into them on the next physics step.
    private const int NoticeFrames = 30;

    /// <summary>Checks that no component's shape overlaps another's and that each lies in the bench's box.</summary>
    public static void ExpectApartOnTheBench(BreakingBay bay, PartId whole)
    {
        var bodies = bay.Ship.Graph.Parts.Where(part => part.StrippedFrom == whole)
            .Select(part => (RigidBody3D)bay.Ship.Bodies.Of(part.Id)).ToList();
        SmokeChecks.ExpectEqual(bodies.Count, 4, $"the components of {whole}");
        var box = DropSmoke.Report<DropReport>(bay, "strip_bench").Point.Box;
        foreach (var body in bodies)
        {
            var center = PieceBodies.CenterIn(bay.Drops, body);
            SmokeChecks.ExpectEqual(box.Contains(center.ToNumerics()), true, $"whether a component is in, {center}");
            SmokeChecks.ExpectEqual(Overlapping(body, bodies), 0, $"the components overlapping the one at {center}");
        }
    }

    /// <summary>Checks that each component wears a surface none of the others does, so they are told apart.</summary>
    public static void ExpectOwnSurfaces(BreakingBay bay, PartId whole)
    {
        var surfaces = bay.Ship.Graph.Parts.Where(part => part.StrippedFrom == whole)
            .Select(part => PartNodes.MeshOf(bay.Ship.Bodies.Of(part.Id), part.Id).Mesh.SurfaceGetMaterial(0))
            .Select(surface => surface.GetInstanceId());
        SmokeChecks.ExpectEqual(surfaces.Distinct().Count(), 4, $"the surfaces of the components of {whole}");
    }

    /// <summary>
    /// Takes the light alloy component of <paramref name="whole"/> to the light alloy bin, then the ferrous one, and
    /// checks the bin's sign after each.
    /// </summary>
    public static async Task ExpectBinned(BreakingBay bay, PartId whole)
    {
        var center = DropSmoke.Center(bay, "light_alloy_bin");
        DropSmoke.Place(bay, Of(bay, whole, new Material("light_alloy")), center);
        await ExpectSign(bay, "1 piece, 48 kg\n100% light alloy, grade A\nWorth 192 credits");
        DropSmoke.Place(bay, Of(bay, whole, new Material("ferrous")), center + new Vector3(2, 0, 0));
        var dragging = $"Dragging it down: 2 kg ferrous from {whole}";
        await ExpectSign(bay, $"2 pieces, 50 kg\n96% light alloy, grade B\nWorth 120 credits\n{dragging}");
    }

    private static PartId Of(BreakingBay bay, PartId whole, Material material) => bay.Ship.Graph.Parts
        .Single(part => part.StrippedFrom == whole && part.Composition[0].Material == material).Id;

    private static async Task ExpectSign(BreakingBay bay, string lines)
    {
        await SmokeChecks.PhysicsFrames(bay.GetTree(), NoticeFrames);
        var sign = bay.Drops.GetNode<Label3D>("light_alloy_bin_sign").Text;
        SmokeChecks.ExpectEqual(sign, $"Light alloy bin\n{lines}", "the sign of the light alloy bin");
    }

    // How many of the others the engine finds inside the body's one shape.
    private static int Overlapping(RigidBody3D body, IReadOnlyList<RigidBody3D> others)
    {
        var shape = body.GetChildren().OfType<CollisionShape3D>().Single();
        var query = new PhysicsShapeQueryParameters3D
        {
            Shape = shape.Shape,
            Transform = shape.GlobalTransform,
            CollisionMask = body.CollisionLayer,
            Exclude = new Godot.Collections.Array<Rid> { body.GetRid() },
        };
        var hits = body.GetWorld3D().DirectSpaceState.IntersectShape(query);
        return hits.Count(hit => others.Contains(hit["collider"].As<RigidBody3D>()));
    }
}
