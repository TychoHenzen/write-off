using Godot;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>Checks the health line and the player's medical-treatment key in the real bay.</summary>
public partial class HealthSmoke : Node
{

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        await SmokeChecks.PhysicsFrames(tree, 2);
        CheckStartingHealth();
        await ShortageHealthCheck.CheckAwakeHealth(Bay, tree);
        await CheckTreatment(tree);
        await CheckUnavailableTreatment();
        await HealthRescueCheck.CheckRescue(Bay, tree);
        await ShortageHealthCheck.CheckRescue(Bay, tree);
        SmokeChecks.Pass(this);
    }

    private void CheckStartingHealth()
    {
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Stored.Health, 100.0, "the starting health");
        SmokeChecks.ExpectEqual(Bay.Stores.Hud.Supplies.Text.Contains("Health 100 of 100"), true,
            "whether the supplies panel shows starting health");
        var controls = $"{Bay.Hud.Readouts.HelpPrimary.Text}\n{Bay.Hud.Readouts.HelpSecondary.Text}";
        SmokeChecks.ExpectEqual(controls.Contains("6    Use one medical treatment"), true,
            "whether the controls help lists the treatment key");
    }

    private async System.Threading.Tasks.Task CheckTreatment(SceneTree tree)
    {
        Bay.Stores.Track(Bay.Stores.Today with
        {
            Stored = Bay.Stores.Today.Stored with { Health = 60, MedicalTreatments = 2 },
        });
        await SmokeChecks.Tap(GetTree(), "use_medical_treatment");
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Stored.Health, 85.0, "the health after one treatment");
        SmokeChecks.ExpectEqual(Bay.Stores.CaptureHealth(), 85.0, "typed capture health after treatment");
        SmokeChecks.ExpectEqual(Bay.Stores.CaptureMedicalTreatments(), 1.0, "typed capture treatment count");
        SmokeChecks.ExpectEqual(Bay.Hud.Readouts.Alert.Text, "INJURED", "the distinct damage warning");
        await WarningFits(tree, new Vector2I(1280, 720));
        SmokeChecks.ExpectEqual(Bay.Hud.Readouts.HealthGauge.Value, 85.0, "health gauge after treatment");
        await WarningFits(tree, new Vector2I(1920, 1080));
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Stored.MedicalTreatments, 1.0, "the treatments left after one use");

        Bay.Stores.Track(Bay.Stores.Today with { Stored = Bay.Stores.Today.Stored with { Health = 100 } });
        await SmokeChecks.Tap(GetTree(), "use_medical_treatment");
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Stored.MedicalTreatments, 1.0, "the treatment left at full health");
    }

    private async System.Threading.Tasks.Task WarningFits(SceneTree tree, Vector2I size)
    {
        SmokeGui.SizeWindow(tree, size);
        await SmokeChecks.PhysicsFrames(tree, 2);
        SmokeChecks.ExpectEqual(GetViewport().GetVisibleRect().Encloses(Bay.Hud.Readouts.Alert.GetGlobalRect()), true,
            $"whether the injury alert fits at {size}");
    }

    private async System.Threading.Tasks.Task CheckUnavailableTreatment()
    {
        Bay.Stores.Track(Bay.Stores.Today with
        {
            Stored = Bay.Stores.Today.Stored with { Health = 60, MedicalTreatments = 0 },
        });
        await SmokeChecks.Tap(GetTree(), "use_medical_treatment");
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Stored.Health, 60.0, "the health without a treatment in stock");
        SmokeChecks.ExpectEqual(Bay.Stores.Hud.Rescue.Text, "No medical treatments available",
            "the notice when no treatment is in stock");
    }


}
