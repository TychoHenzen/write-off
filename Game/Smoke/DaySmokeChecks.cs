using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

internal static class DaySmokeChecks
{
    public static async Task ExpectCuttingGoesOn(BreakingBay bay, SceneTree tree, Node wreck)
    {
        SmokeChecks.ExpectEqual(bay.Berth.Holding, true, "whether the jaws still hold the wreck at dawn");
        SmokeChecks.ExpectEqual(
            GodotObject.IsInstanceValid(wreck), true, "whether the wreck's body is still in the bay");
        await SmokeChecks.Tap(tree, "dev_sort_stock");
        await SmokeChecks.PhysicsFrames(tree, 30);
        SmokeChecks.ExpectAbove(bay.Drops.Caught().Count(), 0, "the pieces cut from the wreck at dawn");
    }
}
