using Godot;
using WriteOff.Core.Tools;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>Checks the health line and the player's medical-treatment key in the real bay.</summary>
public partial class HealthSmoke : Node
{
    private static readonly Vector3 BlowoutEye = new(-6.651f, -1.653f, -3.348f);
    private static readonly Vector3 BlowoutBolt = new(-4.95f, -2.4f, -2.608333f);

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
        await CheckRescue();
        await ShortageHealthCheck.CheckRescue(Bay, tree);
        SmokeChecks.Pass(this);
    }

    private void CheckStartingHealth()
    {
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Stored.Health, 100.0, "the starting health");
        SmokeChecks.ExpectEqual(Bay.Stores.Hud.Supplies.Text.Contains("Health 100 of 100"), true,
            "whether the supplies panel shows starting health");
        var controls = $"{Bay.Hud.HelpPrimary.Text}\n{Bay.Hud.HelpSecondary.Text}";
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
        SmokeChecks.ExpectEqual(Bay.Hud.Alert.Text, "INJURED", "the distinct damage warning");
        await WarningFits(tree, new Vector2I(1280, 720));
        SmokeChecks.ExpectEqual(Bay.Hud.HealthGauge.Value, 85.0, "health gauge after treatment");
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
        SmokeChecks.ExpectEqual(GetViewport().GetVisibleRect().Encloses(Bay.Hud.Alert.GetGlobalRect()), true,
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

    private async System.Threading.Tasks.Task CheckRescue()
    {
        await RescueByBlowout(GetTree());
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Stored.Health, 50.0, "the health after the distress rescue");
        SmokeChecks.ExpectEqual(Bay.Stores.Hud.Rescue.Text.Contains("Your injuries were treated"), true,
            "whether the rescue notice says the injuries were treated");
        SmokeChecks.ExpectEqual(Bay.Berth.Holding, false, "whether the rescue lost the wreck in the jaws");
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Stored.FoodKcal, 90000.0, "the 10% supply loss at rescue");
    }

    private async System.Threading.Tasks.Task RescueByBlowout(SceneTree tree)
    {
        Bay.Berth.DockSeed(1);
        await SmokeChecks.PhysicsFrames(tree, 2);
        BaySmoke.StripSkin(Bay);
        Bay.Stores.Track(Bay.Stores.Today with
        {
            Stored = Bay.Stores.Today.Stored with
            {
                Health = 10,
                FoodKcal = 100000,
                WaterLitres = 1000,
                OxygenKg = 1000,
            },
        });
        await SmokeChecks.Tap(tree, ToolControls.SelectCutter);
        await SmokeChecks.Tap(tree, ToolControls.SwitchCutterMode);
        await BaySmoke.LookFrom(Bay, BlowoutEye, BlowoutBolt);

        await SmokeChecks.Hold(tree, ToolControls.UseTool, 95);
        await SmokeChecks.PhysicsFrames(tree, 2);
    }
}
