using System.Linq;
using Godot;
using WriteOff.Core.Bay;
using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of the three fittings of the hauler of seed 2 that are drawn as hardware: each
/// breaker, valve and airlock hatch is a model in the hardware skin, the hatch fills its plate, and each breaker has
/// its lever and panel toward the front its part names. A hatch sliced in two is no whole hatch any more: its halves
/// are plain plates again, with the marks the plate carried. The models live in the game's own folder, so unlike the
/// fittings of the assets repository they are there in CI too.
/// </summary>
public partial class HardwareModelsSmoke : Node
{
    private const string Skin = "res://Game/Ship/Hardware/hardware.tres";
    private const string HatchLook = "airlock-hatch";
    // A hatch fills its plate whole. The others keep their proportions in a box cut to them, so one stood the wrong way
    // round, or turned a quarter, falls well short of it.
    private const float MinShare = 0.9f;
    private const float MinLean = 0.02f;

    // ASSUMPTION: seed 2 stays the first seed whose hauler has breakers behind its doorways and at a pod, which the
    // generator's own seed lacks. BreakerFrontTests checks that the seeds give each site.
    private const int Seed = 2;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tunables = DataFiles.Load<GeneratorTunables>(Shipyard.GeneratorFile);
        new Berth(Bay, DataFiles.Load<BayLayout>("bay.json"), new Shipyard(tunables, Bay.Ship.Art))
            .DockSeed(Seed);
        await SmokeChecks.PhysicsFrames(GetTree(), 5);

        foreach (var look in new[] { "breaker", "valve", HatchLook })
        {
            var parts = Bay.Ship.Graph.Parts.Where(part => part.Look == look).ToList();
            SmokeChecks.ExpectAbove(parts.Count, 0, $"the {look} parts of the hauler");
            parts.ForEach(ExpectModel);
        }

        Bay.Ship.Graph.Parts.Where(part => part.Look == "breaker").ToList().ForEach(ExpectFront);
        ExpectSlicedHatch();
        SmokeChecks.Pass(this);
    }

    private MeshInstance3D NodeOf(Part part) => PartNodes.MeshOf(Bay.Ship.Bodies.Of(part.Id), part.Id);

    private void ExpectModel(Part part)
    {
        var mesh = (ArrayMesh)NodeOf(part).Mesh;
        var plain = BoxMeshes.Build(part.Shape, mesh.SurfaceGetMaterial(0)).GetFaces().Length;
        SmokeChecks.ExpectAbove(mesh.GetFaces().Length, plain, $"the triangle corners of {part.Id}, a box has {plain}");
        SmokeChecks.ExpectEqual(mesh.SurfaceGetMaterial(0).ResourcePath, Skin, $"the skin of {part.Id}");
        FittingChecks.ExpectFills(part, mesh, part.Look == HatchLook ? 1 - FittingChecks.Tolerance : MinShare);
    }

    // A breaker's lever and panel make its mesh heavier on its front side, so the mesh leans that way off its middle.
    private void ExpectFront(Part part)
    {
        var mesh = (ArrayMesh)NodeOf(part).Mesh;
        var side = Mathf.Sign(part.Shape.Bounds().Center.X);
        var front = part.Front switch
        {
            PartFront.Aft => Vector3.Back,
            PartFront.Outward => Vector3.Right * side,
            _ => Vector3.Left * side,
        };
        var points = mesh.SurfaceGetArrays(0)[(int)Mesh.ArrayType.Vertex].AsVector3Array();
        var lean = points.Average(point => (point - mesh.GetAabb().GetCenter()).Dot(front));
        SmokeChecks.ExpectAbove((float)lean, MinLean, $"how far {part.Id} leans toward its {part.Front} front");
    }

    // The halves of a hatch cut across its width are plain plates in the airlock's colour, still pitted and iced.
    private void ExpectSlicedHatch()
    {
        var hatch = Bay.Ship.Graph.Parts.First(part => part.Look == HatchLook);
        var plane = new System.Numerics.Plane(System.Numerics.Vector3.UnitZ, -hatch.Shape.Bounds().Center.Z);
        var sliced = Slicing.Slice(Bay.Ship.Graph, new PartSlice(hatch.Id, plane), 0);
        Bay.Ship.Apply(sliced);
        foreach (var half in new[] { sliced.Part, sliced.Offcut }.Select(Bay.Ship.Graph.Part))
        {
            SmokeChecks.ExpectEqual(half.Look, "airlock", $"the look of {half.Id}, a half of the hatch");
            FittingChecks.ExpectPlainBox(half, (ArrayMesh)NodeOf(half).Mesh);
            SmokeChecks.ExpectEqual(NodeOf(half).MaterialOverlay is null, false, $"whether {half.Id} bears its marks");
        }
    }
}
