using System.Linq;
using Godot;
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
}
