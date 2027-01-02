using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Ring;
using WriteOff.Core.Saves;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Ring;

namespace WriteOff.Game.Smoke;

internal static class RingReadoutChecks
{
    internal static void ExpectReady(RingField ring)
    {
        var collisions = ring.GetChildren().OfType<StaticBody3D>()
            .Where(body => body.Name.ToString().StartsWith("Grains-"))
            .Sum(body => body.GetChildCount());
        var visible = ring.GetChildren().OfType<MultiMeshInstance3D>()
            .Where(scatter => scatter.IsVisibleInTree())
            .Sum(scatter => scatter.Multimesh.InstanceCount);
        var layout = DataFiles.Load<RingLayout>("ring.json");
        var expectedGrains = layout.Grains(ring.GetParent<BreakingBay>().Story.World.Spots).Count;

        SmokeChecks.ExpectEqual(ring.Wrecks.Count, 10, "the wrecks in the ring");
        SmokeChecks.ExpectEqual(visible, expectedGrains, "the visible ring debris instances");
        SmokeChecks.ExpectEqual(collisions, expectedGrains, "the ring debris collision shapes");
        SmokeChecks.ExpectEqual(ring.Wrecks.Any(wreck => wreck.Seed == 1), true, "the seed 1 wreck");
    }

    internal static async Task WaitForSavedRing(SceneTree tree, RingField ring, SavedRing saved)
    {
        ReportRestore("begin", ring, saved);
        var progress = Stopwatch.StartNew();
        while (!ring.IsBuilt && !ring.IsBuildFailed)
        {
            await SmokeChecks.PhysicsFrames(tree, 1);
            if (progress.Elapsed.TotalSeconds >= 5)
            {
                ReportRestore("progress", ring, saved);
                progress.Restart();
            }
        }

        await SmokeChecks.PhysicsFrames(tree, 2);
        ReportRestore("done", ring, saved);
        SmokeChecks.ExpectEqual(Matches(ring, saved), true,
            "the completed restored ring has the saved wreck identities and crushed parts");
    }

    private static void ReportRestore(string stage, RingField ring, SavedRing saved) =>
        GD.Print($"RING RESTORE CHECK: {stage}, actual={ring.Bodies.Count}, expected={saved.Wrecks.Count}, "
            + $"built={ring.IsBuilt}, building={ring.IsBuilding}, failed={ring.IsBuildFailed}");

    private static bool Matches(RingField ring, SavedRing saved) =>
        ring.IsBuilt
        && ring.Bodies.Count == saved.Wrecks.Count
        && ring.Bodies.Zip(saved.Wrecks).All(pair =>
            pair.First.Seed == pair.Second.Seed
            && pair.First.Damage.CrushedParts.SequenceEqual(pair.Second.Crushed));
}
