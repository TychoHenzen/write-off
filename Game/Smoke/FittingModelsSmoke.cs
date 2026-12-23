using System;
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
/// A scripted check of the four fittings that were plain coloured boxes, in the docked hauler of the generator file's
/// seed: every crate, chair, reactor core and log terminal is drawn as a model that fills its own box, wearing the
/// hauler fittings' material, a tall crate is drawn as a tall model, each chair has its backrest away from the console
/// ahead of it, and the terminal's screen is on its face toward the bow, where its records are shown inside the
/// screen's own bounds. CI never checks out the assets repository, so there each fitting stays a plain box, and the
/// check expects that look instead.
/// </summary>
public partial class FittingModelsSmoke : Node
{
    private const string Skin = "res://Assets/Materials/write-off/hauler-fittings.tres";
    // A hauler's parts are a little smaller than the generator file's sizes, and a model keeps its proportions, so a
    // thin one such as the terminal fills its depth less than its width.
    private const float MinShare = 0.9f;
    private int _notes;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tunables = DataFiles.Load<GeneratorTunables>(Shipyard.GeneratorFile);
        new Berth(Bay, DataFiles.Load<BayLayout>("bay.json"), new Shipyard(tunables, Bay.Ship.Art))
            .DockSeed(tunables.Seed);
        await SmokeChecks.PhysicsFrames(GetTree(), 5);

        // ASSUMPTION: the fittings' skin is in the assets repository exactly when the models are, so no skin file
        // means a clone without the art, where each part keeps its plain box.
        var art = ResourceLoader.Exists(Skin);
        foreach (var look in new[] { "crate", "reactor-core", "chair", "log-terminal" })
        {
            var parts = Bay.Ship.Graph.Parts.Where(part => part.Look == look).ToList();
            SmokeChecks.ExpectAbove(parts.Count, 0, $"the {look} parts of the hauler");
            parts.ForEach(part => ExpectPart(part, look, art));
        }

        if (art)
        {
            SmokeChecks.ExpectAbove(_notes, 0, "the notes on the log terminal screens of the hauler");
        }

        SmokeChecks.Pass(this);
    }

    private void ExpectPart(Part part, string look, bool art)
    {
        if (art)
        {
            ExpectModel(part, look);
        }
        else
        {
            FittingChecks.ExpectPlainBox(part, MeshOf(part));
        }
    }

    private ArrayMesh MeshOf(Part part) => (ArrayMesh)PartNodes.MeshOf(Bay.Ship.Bodies.Of(part.Id), part.Id).Mesh;

    private void ExpectModel(Part part, string look)
    {
        var mesh = MeshOf(part);
        var arrays = mesh.SurfaceGetArrays(0);
        var points = arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
        var plain = BoxMeshes.Build(part.Shape, mesh.SurfaceGetMaterial(0)).GetFaces().Length;
        var corners = mesh.GetFaces().Length;
        SmokeChecks.ExpectAbove(corners, plain, $"the triangle corners of {part.Id}, a plain box has {plain}");
        var skin = mesh.SurfaceGetMaterial(0).ResourcePath;
        SmokeChecks.ExpectEqual(skin == Skin, true, $"whether {part.Id} wears the fittings' skin");
        FittingChecks.ExpectFills(part, mesh, MinShare);
        var cells = arrays[(int)Mesh.ArrayType.TexUV].AsVector2Array();
        var middle = mesh.GetAabb().GetCenter().Z;
        if (look == "chair")
        {
            var from = mesh.GetAabb().Position.Y + (mesh.GetAabb().Size.Y * 0.8f);
            var top = points.Where(point => point.Y > from).Average(point => point.Z);
            SmokeChecks.ExpectEqual(top > middle, true, $"whether {part.Id} has its backrest aft");
            FittingChecks.ExpectConsoleAhead(Bay.Ship.Graph, part);
        }

        if (look == "log-terminal")
        {
            var screen = points.Where((_, at) => Math.Abs(cells[at].X - ModelScreen.Cell) < 0.01f).Average(at => at.Z);
            SmokeChecks.ExpectEqual(screen < middle, true, $"whether {part.Id} has its screen fore");
            _notes += TerminalScreenCheck.Expect(PartNodes.MeshOf(Bay.Ship.Bodies.Of(part.Id), part.Id), part.Id.Value);
        }
    }
}
