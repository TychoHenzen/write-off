using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;
using WriteOff.Game.Stress;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of the next hauler key, which the help lists: with pieces of the first hauler adrift, a tap docks
/// the aluminium Meridian hauler of the next seed on the same node, with nothing of the first one left and its own
/// pieces free to break, and two more taps dock the two haulers after it. Each docking reads out its own ship, and
/// each of the four ships is arranged differently from the others.
/// </summary>
public partial class NextHaulerSmoke : Node
{
    private const int SettleFrames = 60;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var controls = $"{Bay.Hud.Readouts.HelpPrimary.Text}\n{Bay.Hud.Readouts.HelpSecondary.Text}";
        var listed = controls.Contains("N    Dock the next hauler");
        SmokeChecks.ExpectEqual(listed, true, "whether the help lists the next hauler key");
        var (pose, beams, reports) = (Bay.Ship.Transform, Bay.Beams.Emitters.Count, Bay.Drops.Reports.Count);
        var seen = new List<string> { Arranged() };
        ExpectLabels(("FUEL", 6), ("BREAKER", 0));
        Breakup.Unbolt(Bay.Ship);
        await SmokeChecks.PhysicsFrames(GetTree(), SettleFrames);

        await Dock("Seed 2: Meridian Kinetic, middle, 62 m");
        ReportedShip.Expect(Bay, "- Docked ship: Meridian Kinetic, middle, 62 m, seed 2");
        seen.Add(Arranged());
        SmokeChecks.ExpectEqual(Bay.Ship.Transform, pose, "the pose of the node Ship");
        SmokeChecks.ExpectEqual(Bay.Beams.Emitters.Count, beams, "the beam emitters");
        SmokeChecks.ExpectEqual(Bay.Drops.Reports.Count, reports, "the drop points' reports");
        ExpectLabels(("FUEL", 0), ("BREAKER", 6), ("VALVE", 6));
        ExpectAluminium(new PartId("cargo3-hull-port-0"));
        Breakup.Unbolt(Bay.Ship);
        await SmokeChecks.PhysicsFrames(GetTree(), SettleFrames);
        var free = Bay.Ship.Bodies.Free.All.Count;
        SmokeChecks.ExpectAbove(free, BaySmoke.Bolted(Bay) / 2, "the free pieces of the second hauler");

        await DockTheLastTwo(seen);
        SmokeChecks.ExpectEqual(seen.Distinct().Count(), 4, $"the layouts of {string.Join(" | ", seen)}");
        SmokeChecks.Pass(this);
    }

    private string Arranged() => Arrangements.Of(Bay.Ship.Graph);

    private async Task DockTheLastTwo(List<string> seen)
    {
        await Dock("Seed 3: Halvorsen Yards, early, 48 m");
        ReportedShip.Expect(Bay, "- Docked ship: Halvorsen Yards, early, 48 m, seed 3");
        seen.Add(Arranged());
        await Dock("Seed 4: Meridian Kinetic, middle, 69 m");
        seen.Add(Arranged());
    }

    // Taps the key and expects the named hauler, whole, with no body of the ship before it.
    private async Task Dock(string title)
    {
        await SmokeChecks.Tap(GetTree(), UiActions.NextHauler);
        await SmokeChecks.PhysicsFrames(GetTree(), SettleFrames);
        SmokeChecks.ExpectEqual(Bay.Hud.Nameplate.Text, title, "the HUD's title");
        var clamp = $"Clamp point: keel joins all {Bay.Ship.Graph.Parts.Count} parts";
        SmokeChecks.ExpectEqual(Bay.Hud.Inspection.Text.Split('\n')[0], clamp, "the readout's clamp line");
        SmokeChecks.ExpectEqual(Bay.Ship.Bodies.Free.All.Count, 0, "the free pieces just docked");
        var bodies = Bay.Ship.GetChildren().OfType<CollisionObject3D>().Count();
        SmokeChecks.ExpectEqual(bodies, 1, "the bodies of the docked ship");
    }

    private void ExpectLabels(params (string Text, int Count)[] expected)
    {
        var texts = Bay.Ship.FindChildren("*", nameof(Label3D), true, false).Cast<Label3D>().Select(l => l.Text)
            .ToList();
        foreach (var (text, count) in expected)
        {
            SmokeChecks.ExpectEqual(texts.Count(found => found == text), count, $"the signs reading {text}");
        }
    }

    private void ExpectAluminium(PartId plate)
    {
        var mesh = PartNodes.MeshOf(Bay.Ship.Bodies.Of(plate), plate).Mesh;
        var worn = mesh.SurfaceGetMaterial(0) == Bay.Ship.Art.Finishes["light_alloy"];
        SmokeChecks.ExpectEqual(worn, true, "whether a Meridian plate wears the aluminium finish");
    }
}
