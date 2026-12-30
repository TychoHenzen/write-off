using Godot;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>Checks health while awake and the rescue after a night without water.</summary>
internal static class ShortageHealthCheck
{
    public static async System.Threading.Tasks.Task CheckAwakeHealth(BreakingBay bay, SceneTree tree)
    {
        bay.Stores.Track(bay.Stores.Today with
        {
            Stored = bay.Stores.Today.Stored with { Health = 60, FoodKcal = 0, WaterLitres = 0 },
        });
        await SmokeChecks.PhysicsFrames(tree, 30);

        SmokeChecks.ExpectEqual(bay.Stores.Today.Stored.Health, 60.0, "health while awake without food or water");
    }

    public static async System.Threading.Tasks.Task CheckRescue(BreakingBay bay, SceneTree tree)
    {
        bay.Berth.DockSeed(1);
        bay.Stores.Track(bay.Stores.Today with
        {
            Stored = bay.Stores.Today.Stored with
            {
                Health = 20,
                FoodKcal = 100000,
                WaterLitres = 0,
                OxygenKg = 1000,
            },
        });
        await SmokeChecks.Tap(tree, "end_day");
        await SmokeChecks.Tap(tree, "end_day");
        await SmokeChecks.Tap(tree, "end_day");
        await SmokeChecks.PhysicsFrames(tree, 2);

        SmokeChecks.ExpectEqual(bay.Stores.Today.Stored.WaterLitres, 8.0, "water after a thirst distress call");
        SmokeChecks.ExpectEqual(bay.Stores.Today.Stored.Health, 50.0, "health after a thirst distress call");
        SmokeChecks.ExpectEqual(bay.Berth.Holding, false, "whether thirst rescue loses the wreck");
    }
}
