using Godot;
using WriteOff.Core.Tools;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

internal static class HealthRescueCheck
{
    private static readonly Vector3 BlowoutEye = new(-6.651f, -1.653f, -3.348f);
    private static readonly Vector3 BlowoutBolt = new(-4.95f, -2.4f, -2.608333f);

    internal static async System.Threading.Tasks.Task CheckRescue(BreakingBay bay, SceneTree tree)
    {
        await RescueByBlowout(bay, tree);
        SmokeChecks.ExpectEqual(bay.Stores.Today.Stored.Health, 50.0, "the health after the distress rescue");
        SmokeChecks.ExpectEqual(bay.Stores.Hud.Rescue.Text.Contains("Your injuries were treated"), true,
            "whether the rescue notice says the injuries were treated");
        SmokeChecks.ExpectEqual(bay.Berth.Holding, false, "whether the rescue lost the wreck in the jaws");
        SmokeChecks.ExpectEqual(bay.Stores.Today.Stored.FoodKcal, 90000.0, "the 10% supply loss at rescue");
    }

    private static async System.Threading.Tasks.Task RescueByBlowout(BreakingBay bay, SceneTree tree)
    {
        bay.Berth.DockSeed(1);
        await SmokeChecks.PhysicsFrames(tree, 2);
        BaySmoke.StripSkin(bay);
        bay.Stores.Track(bay.Stores.Today with
        {
            Stored = bay.Stores.Today.Stored with
            {
                Health = 10,
                FoodKcal = 100000,
                WaterLitres = 1000,
                OxygenKg = 1000,
            },
        });
        await SmokeChecks.Tap(tree, ToolControls.SelectCutter);
        await SmokeChecks.Tap(tree, ToolControls.SwitchCutterMode);
        await BaySmoke.LookFrom(bay, BlowoutEye, BlowoutBolt);

        await SmokeChecks.Hold(tree, ToolControls.UseTool, 95);
        await SmokeChecks.PhysicsFrames(tree, 2);
    }
}
