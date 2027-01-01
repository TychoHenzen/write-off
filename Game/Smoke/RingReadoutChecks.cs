using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Saves;
using WriteOff.Game.Ring;

namespace WriteOff.Game.Smoke;

internal static class RingReadoutChecks
{
    private const int VisibleGrains = 3931;

    internal static void ExpectReady(RingField ring)
    {
        var collisions = ring.GetChildren().OfType<StaticBody3D>()
            .Where(body => body.Name.ToString().StartsWith("Grains-"))
            .Sum(body => body.GetChildCount());
        var visible = ring.GetChildren().OfType<MultiMeshInstance3D>()
            .Where(scatter => scatter.IsVisibleInTree())
            .Sum(scatter => scatter.Multimesh.InstanceCount);

        SmokeChecks.ExpectEqual(ring.Wrecks.Count, 10, "the wrecks in the ring");
        SmokeChecks.ExpectEqual(visible, VisibleGrains, "the visible ring debris instances");
        SmokeChecks.ExpectEqual(collisions, VisibleGrains, "the ring debris collision shapes");
        SmokeChecks.ExpectEqual(ring.Wrecks.Any(wreck => wreck.Seed == 1), true, "the seed 1 wreck");
    }

    internal static async Task WaitForSavedRing(SceneTree tree, RingField ring, SavedRing saved)
    {
        GD.Print($"RING RESTORE CHECK: begin, actual={ring.Bodies.Count}, expected={saved.Wrecks.Count}, building={ring.IsBuilding}");
        var progress = Stopwatch.StartNew();
        while (!ring.IsBuilt && !ring.IsBuildFailed)
        {
            await SmokeChecks.PhysicsFrames(tree, 1);
            if (progress.Elapsed.TotalSeconds >= 5)
            {
                GD.Print($"RING RESTORE CHECK: actual={ring.Bodies.Count}, expected={saved.Wrecks.Count}, building={ring.IsBuilding}");
                progress.Restart();
            }
        }

        await SmokeChecks.PhysicsFrames(tree, 2);
        GD.Print($"RING RESTORE CHECK: done, actual={ring.Bodies.Count}, expected={saved.Wrecks.Count}, built={ring.IsBuilt}, failed={ring.IsBuildFailed}");
        SmokeChecks.ExpectEqual(Matches(ring, saved), true, "the completed restored ring has the saved wreck identities and crushed parts");
    }

    private static bool Matches(RingField ring, SavedRing saved) =>
        ring.IsBuilt
        && ring.Bodies.Count == saved.Wrecks.Count
        && ring.Bodies.Zip(saved.Wrecks).All(pair =>
            pair.First.Seed == pair.Second.Seed
            && pair.First.Damage.CrushedParts.SequenceEqual(pair.Second.Crushed));
}
