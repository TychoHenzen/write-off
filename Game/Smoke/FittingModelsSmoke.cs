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
/// screen's own bounds.
/// </summary>
public partial class FittingModelsSmoke : Node
{
    private const float Tolerance = 0.01f;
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

        foreach (var look in new[] { "crate", "reactor-core", "chair", "log-terminal" })
        {
            var parts = Bay.Ship.Graph.Parts.Where(part => part.Look == look).ToList();
            SmokeChecks.ExpectAbove(parts.Count, 0, $"the {look} parts of the hauler");
            parts.ForEach(part => ExpectModel(part, look));
        }

        SmokeChecks.ExpectAbove(_notes, 0, "the notes on the log terminal screens of the hauler");
        SmokeChecks.Pass(this);
    }

    private void ExpectModel(Part part, string look)
    {
        var mesh = (ArrayMesh)PartNodes.MeshOf(Bay.Ship.Bodies.Of(part.Id), part.Id).Mesh;
        var arrays = mesh.SurfaceGetArrays(0);
        var points = arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
        SmokeChecks.ExpectAbove(points.Length, 24, $"the vertices of {part.Id}, where a plain box has 24");
        var skin = mesh.SurfaceGetMaterial(0).ResourcePath;
        SmokeChecks.ExpectEqual(skin.Contains("hauler-fittings"), true, $"whether {part.Id} wears the fittings' skin");
        var share = mesh.GetAabb().Size / part.Shape.Bounds().Size.ToGodot();
        var least = Mathf.Min(share.X, Mathf.Min(share.Y, share.Z));
        var most = Mathf.Max(share.X, Mathf.Max(share.Y, share.Z));
        SmokeChecks.ExpectAbove(least, MinShare, $"how much of its box {part.Id} fills");
        SmokeChecks.ExpectBelow(most, 1 + Tolerance, $"how far {part.Id} sticks out of its box");
        var cells = arrays[(int)Mesh.ArrayType.TexUV].AsVector2Array();
        var middle = mesh.GetAabb().GetCenter().Z;
        if (look == "chair")
        {
            var from = mesh.GetAabb().Position.Y + (mesh.GetAabb().Size.Y * 0.8f);
            var top = points.Where(point => point.Y > from).Average(point => point.Z);
            SmokeChecks.ExpectEqual(top > middle, true, $"whether {part.Id} has its backrest aft");
            ExpectConsoleAhead(part);
        }

        if (look == "log-terminal")
        {
            var screen = points.Where((_, at) => Math.Abs(cells[at].X - ModelScreen.Cell) < 0.01f).Average(at => at.Z);
            SmokeChecks.ExpectEqual(screen < middle, true, $"whether {part.Id} has its screen fore");
            _notes += TerminalScreenCheck.Expect(PartNodes.MeshOf(Bay.Ship.Bodies.Of(part.Id), part.Id), part.Id.Value);
        }
    }

    private void ExpectConsoleAhead(Part chair)
    {
        var room = chair.Id.Value[..chair.Id.Value.IndexOf('-', StringComparison.Ordinal)];
        var ahead = Bay.Ship.Graph.Parts.Where(part => part.Look == "console"
            && part.Id.Value.StartsWith($"{room}-", StringComparison.Ordinal))
            .Any(console => console.Shape.Bounds().Center.Z < chair.Shape.Bounds().Center.Z);
        SmokeChecks.ExpectEqual(ahead, true, $"whether a console of the bridge stands ahead of {chair.Id}");
    }
}
