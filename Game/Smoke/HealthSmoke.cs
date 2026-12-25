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
        await SmokeChecks.PhysicsFrames(GetTree(), 2);
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Stored.Health, 100.0, "the starting health");
        SmokeChecks.ExpectEqual(Bay.Stores.Hud.Supplies.Text.Contains("Health 100 of 100"), true,
            "whether the supplies panel shows starting health");
        SmokeChecks.ExpectEqual(Bay.Hud.Help.Text.Contains("6    Use one medical treatment"), true,
            "whether the controls help lists the treatment key");

        Bay.Stores.Track(Bay.Stores.Today with
        {
            Stored = Bay.Stores.Today.Stored with { Health = 60, MedicalTreatments = 2 },
        });
        await SmokeChecks.Tap(GetTree(), "use_medical_treatment");
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Stored.Health, 85.0, "the health after one treatment");
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Stored.MedicalTreatments, 1.0, "the treatments left after one use");

        Bay.Stores.Track(Bay.Stores.Today with { Stored = Bay.Stores.Today.Stored with { Health = 100 } });
        await SmokeChecks.Tap(GetTree(), "use_medical_treatment");
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Stored.MedicalTreatments, 1.0, "the treatment left at full health");

        Bay.Stores.Track(Bay.Stores.Today with { Stored = Bay.Stores.Today.Stored with { Health = 10 } });
        Bay.Stores.Injure(10);
        await SmokeChecks.PhysicsFrames(GetTree(), 2);
        SmokeChecks.ExpectEqual(Bay.Stores.Today.Stored.Health, 50.0, "the health after the distress rescue");
        SmokeChecks.ExpectEqual(Bay.Stores.Hud.Rescue.Text.Contains("Your injuries were treated"), true,
            "whether the rescue notice says the injuries were treated");
        SmokeChecks.Pass(this);
    }
}
