using System.Linq;
using Godot;
using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;
using WriteOff.Game.Stress;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of the bay as the game starts it: it docks the hauler the generator makes from the seed in
/// generator.json, the HUD names it and reads out what the validation pass found, a sign names each room, its pipes
/// wear their own look, and the tools' changes break it into pieces that float free without knocking one another
/// about. The validation pass takes the suit to be as wide as the player's collision ball.
/// </summary>
public partial class GeneratedShipSmoke : Node
{
    private const int SettleFrames = 60;
    private const float AtRest = 0.05f;

    private static readonly string[] Rooms = ["Airlock", "Bridge", "Cargo", "Drive", "Quarters", "Reactor"];

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tunables = DataFiles.Load<GeneratorTunables>("generator.json");
        var suit = (SphereShape3D)Bay.Player.GetNode<CollisionShape3D>("Body").Shape;
        SmokeChecks.ExpectEqual(tunables.SuitWidth, suit.Radius * 2, "the suit width the validation pass uses");
        var hauler = ShipGenerator.Generate(tunables.Seed, tunables);
        SmokeChecks.ExpectEqual(Bay.Hud.Nameplate.Text, hauler.Stats.TitleOfSeed(tunables.Seed), "the HUD's title");
        var readout = ShipInspection.Of(hauler, tunables).Readout;
        SmokeChecks.ExpectEqual(Bay.Hud.Inspection.Text, readout, "the HUD's validation readout");
        await InspectOnDemand(readout);
        var signs = Bay.Ship.FindChildren("*", nameof(Label3D), true, false).Cast<Label3D>().Select(l => l.Text);
        SmokeChecks.ExpectEqual(Rooms.Except(signs).Count(), 0, "the rooms without a sign");
        ExpectPipeLook();

        Breakup.Unbolt(Bay.Ship);
        await SmokeChecks.PhysicsFrames(GetTree(), SettleFrames);
        var pieces = Bay.Ship.Bodies.Free.All.ToList();
        SmokeChecks.ExpectAbove(pieces.Count, BaySmoke.Bolted(Bay) / 2, "the free pieces once unbolted");
        var fastest = pieces.Max(body => body.LinearVelocity.Length());
        SmokeChecks.ExpectBelow(fastest, AtRest, "the speed of the fastest freed piece");
        SmokeChecks.Pass(this);
    }

    private async System.Threading.Tasks.Task InspectOnDemand(string readout)
    {
        SmokeChecks.ExpectEqual(Bay.Hud.Inspection.IsVisibleInTree(), false, "validation hidden at spawn");
        await SmokeChecks.Tap(GetTree(), UiActions.ToggleStationStatus);
        SmokeChecks.ExpectEqual(Bay.Hud.Inspection.IsVisibleInTree(), true, "validation shown on demand");
        SmokeChecks.ExpectEqual(Bay.Hud.Inspection.Text, readout, "the complete on-demand inspection");
        await SmokeChecks.Tap(GetTree(), UiActions.ReleaseMouse);
        SmokeChecks.ExpectEqual(Bay.Hud.Inspection.IsVisibleInTree(), false, "validation hidden after Escape");
    }

    private void ExpectPipeLook()
    {
        var pipe = new PartId("fuel-pipe-cargo3");
        var mesh = PartNodes.MeshOf(Bay.Ship.Bodies.Of(pipe), pipe).Mesh;
        var worn = mesh.SurfaceGetMaterial(0) == Bay.Ship.Art.Looks["pipe-fuel"];
        SmokeChecks.ExpectEqual(worn, true, "whether the fuel main wears the fuel pipe's look");
    }
}
